using System;
using System.Data;
using FixSteps.BLL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.DAL
{
    public sealed class RepairRepository
    {
        public DataTable List()
        {
            return DbHelper.Table(@"SELECT j.JobID,j.JobNo,c.FullName AS Customer,c.Phone,d.Brand+' '+d.Model AS Device,d.IMEI,j.Status,j.ReportedIssue,j.Diagnosis,j.EstimatedCost,j.AdvancePaid,j.ExpectedDate,j.ReceivedDate,j.AssignedTo,u.FullName AS Technician,d.AccessoriesLeft,d.ConditionNotes,j.RowVersion
                FROM RepairJobs j JOIN Customers c ON c.CustomerID=j.CustomerID JOIN Devices d ON d.DeviceID=j.DeviceID LEFT JOIN Users u ON u.UserID=j.AssignedTo ORDER BY j.JobID DESC");
        }
        public DataTable Technicians() { return DbHelper.Table("SELECT UserID,FullName FROM Users WHERE Role='Technician' AND IsActive=1 ORDER BY FullName"); }
        public DataTable History(int jobId) { return DbHelper.Table("SELECT l.ChangedAt,l.OldStatus,l.NewStatus,l.Remarks,u.FullName AS ChangedBy FROM RepairStatusLog l LEFT JOIN Users u ON u.UserID=l.ChangedBy WHERE l.JobID=@id ORDER BY l.LogID",DbHelper.Parameter("@id",jobId)); }
        public DataTable Parts(int jobId) { return DbHelper.Table("SELECT p.Name,r.Qty,r.UnitPrice FROM RepairParts r JOIN Products p ON p.ProductID=r.ProductID WHERE r.JobID=@id",DbHelper.Parameter("@id",jobId)); }
        public string Create(RepairJob job,UserSession user)
        {
            using(var connection=DbHelper.Open())
            using(var transaction=connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int customerId;
                    using(var command=DbHelper.Command(connection,transaction,"SELECT CustomerID FROM Devices WITH(UPDLOCK,HOLDLOCK) WHERE DeviceID=@id",DbHelper.Parameter("@id",job.DeviceID)))
                    {
                        var result=command.ExecuteScalar();
                        if(result==null) throw new ValidationException("DeviceID","Select an existing device.");
                        customerId=(int)result;
                    }
                    using(var command=DbHelper.Command(connection,transaction,"SELECT COUNT(*) FROM RepairJobs WHERE DeviceID=@id AND Status NOT IN ('Delivered','Cancelled','Unrepairable')",DbHelper.Parameter("@id",job.DeviceID)))
                        if((int)command.ExecuteScalar()>0) throw new ValidationException("DeviceID","This device already has an active repair.");
                    if(job.AssignedTo.HasValue)
                        using(var command=DbHelper.Command(connection,transaction,"SELECT COUNT(*) FROM Users WHERE UserID=@id AND Role='Technician' AND IsActive=1",DbHelper.Parameter("@id",job.AssignedTo.Value)))
                            if((int)command.ExecuteScalar()!=1) throw new ValidationException("AssignedTo","Select an active technician.");
                    int year=DateTime.Now.Year;
                    int next;
                    using(var command=DbHelper.Command(connection,transaction,@"IF NOT EXISTS(SELECT 1 FROM JobNumberCounters WITH(UPDLOCK,HOLDLOCK) WHERE YearNumber=@year) INSERT INTO JobNumberCounters(YearNumber,LastNumber) VALUES(@year,0);
                        UPDATE JobNumberCounters SET LastNumber=LastNumber+1 OUTPUT INSERTED.LastNumber WHERE YearNumber=@year",DbHelper.Parameter("@year",year)))
                        next=(int)command.ExecuteScalar();
                    string jobNo="FS-R-"+year+"-"+next.ToString("D4");
                    int id;
                    using(var command=DbHelper.Command(connection,transaction,@"INSERT INTO RepairJobs(JobNo,DeviceID,CustomerID,ReportedIssue,EstimatedCost,AdvancePaid,ExpectedDate,AssignedTo)
                        OUTPUT INSERTED.JobID VALUES(@no,@device,@customer,@issue,@estimate,@advance,@expected,@assigned)",DbHelper.Parameter("@no",jobNo),DbHelper.Parameter("@device",job.DeviceID),DbHelper.Parameter("@customer",customerId),DbHelper.Parameter("@issue",job.ReportedIssue),DbHelper.Parameter("@estimate",job.EstimatedCost),DbHelper.Parameter("@advance",job.AdvancePaid),DbHelper.Parameter("@expected",job.ExpectedDate.Date),DbHelper.Parameter("@assigned",job.AssignedTo)))
                        id=(int)command.ExecuteScalar();
                    using(var command=DbHelper.Command(connection,transaction,"INSERT INTO RepairStatusLog(JobID,NewStatus,Remarks,ChangedBy) VALUES(@id,'Received',N'Device received at counter',@user)",DbHelper.Parameter("@id",id),DbHelper.Parameter("@user",user.UserID))) command.ExecuteNonQuery();
                    transaction.Commit(); return jobNo;
                }
                catch { transaction.Rollback(); throw; }
            }
        }
        public void ChangeStatus(int id,string next,string remarks,byte[] expectedVersion,UserSession user)
        {
            using(var connection=DbHelper.Open())
            using(var transaction=connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    string current,jobNo; int? assigned; byte[] version;
                    using(var command=DbHelper.Command(connection,transaction,"SELECT Status,AssignedTo,RowVersion,JobNo FROM RepairJobs WITH(UPDLOCK,HOLDLOCK) WHERE JobID=@id",DbHelper.Parameter("@id",id)))
                    using(var reader=command.ExecuteReader())
                    {
                        if(!reader.Read()) throw new ValidationException("JobID","Repair no longer exists.");
                        current=reader.GetString(0); assigned=reader.IsDBNull(1)?(int?)null:reader.GetInt32(1); version=(byte[])reader[2]; jobNo=reader.GetString(3);
                    }
                    if(!System.Linq.Enumerable.SequenceEqual(version,expectedVersion??new byte[0])) throw new ValidationException("Status","This repair changed elsewhere. Refresh before updating.");
                    if(user.Role=="Technician" && assigned!=user.UserID) throw new UnauthorizedAccessException("Only the assigned technician can update this repair.");
                    if(user.Role=="Counter" && next!="Delivered" && next!="Cancelled") throw new UnauthorizedAccessException("A technician or administrator must update technical progress.");
                    if(!RepairWorkflow.CanMove(current,next)) throw new ValidationException("Status","This status transition is not allowed.");
                    if(next=="Delivered")
                        using(var command=DbHelper.Command(connection,transaction,"SELECT COUNT(*) FROM Sales WHERE JobID=@id AND AmountPaid+AdvanceApplied=Total",DbHelper.Parameter("@id",id)))
                            if((int)command.ExecuteScalar()!=1) throw new ValidationException("Status","A paid repair bill is required. Billing is pending Part B integration.");
                    using(var command=DbHelper.Command(connection,transaction,"UPDATE RepairJobs SET Status=@next,DeliveredDate=CASE WHEN @next='Delivered' THEN GETDATE() ELSE NULL END WHERE JobID=@id",DbHelper.Parameter("@next",next),DbHelper.Parameter("@id",id))) command.ExecuteNonQuery();
                    using(var command=DbHelper.Command(connection,transaction,"INSERT INTO RepairStatusLog(JobID,OldStatus,NewStatus,Remarks,ChangedBy) VALUES(@id,@old,@next,@remarks,@user)",DbHelper.Parameter("@id",id),DbHelper.Parameter("@old",current),DbHelper.Parameter("@next",next),DbHelper.Parameter("@remarks",remarks),DbHelper.Parameter("@user",user.UserID))) command.ExecuteNonQuery();
                    string message="FixSteps: repair "+jobNo+" is now "+next+".";
                    using(var command=DbHelper.Command(connection,transaction,"INSERT INTO Notifications(JobID,Message) VALUES(@id,@message)",DbHelper.Parameter("@id",id),DbHelper.Parameter("@message",message))) command.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch { transaction.Rollback(); throw; }
            }
        }
    }
}
