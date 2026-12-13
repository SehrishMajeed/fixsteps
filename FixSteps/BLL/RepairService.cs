using System;
using System.Data;
using System.Linq;
using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class RepairService
    {
        private readonly UserSession _user;
        private readonly RepairRepository _repository=new RepairRepository();
        public RepairService(UserSession user) { _user=user; }
        public DataTable Search(string text,string status,DateTime? since,int? technician)
        {
            Access.Require(_user,"Admin","Counter","Technician");
            var table=_repository.List();
            var rows=table.AsEnumerable().Where(row =>
                (string.IsNullOrEmpty(status)||row["Status"].ToString()==status) &&
                (!since.HasValue||((DateTime)row["ReceivedDate"]).Date>=since.Value.Date) &&
                (!technician.HasValue||row.Field<int?>("AssignedTo")==technician) &&
                new[]{"Customer","IMEI","JobNo","Device"}.Any(column=>row[column].ToString().IndexOf(text??"",StringComparison.OrdinalIgnoreCase)>=0)).ToList();
            return rows.Count==0?table.Clone():rows.CopyToDataTable();
        }
        public DataRow Get(int id) { var table=Search("","",null,null); return table.AsEnumerable().First(row=>(int)row["JobID"]==id); }
        public DataTable Technicians() { Access.Require(_user,"Admin","Counter","Technician"); return _repository.Technicians(); }
        public DataTable History(int id) { Access.Require(_user,"Admin","Counter","Technician"); return _repository.History(id); }
        public DataTable Parts(int id) { Access.Require(_user,"Admin","Counter","Technician"); return _repository.Parts(id); }
        public string Create(RepairJob job)
        {
            Access.Require(_user,"Admin","Counter");
            job.ReportedIssue=Validator.Required(job.ReportedIssue,"ReportedIssue",250);
            if(job.EstimatedCost<0||job.EstimatedCost>99999999.99m) throw new ValidationException("EstimatedCost","Enter an estimate between Rs. 0 and Rs. 99,999,999.99.");
            if(job.AdvancePaid<0||job.AdvancePaid>job.EstimatedCost) throw new ValidationException("AdvancePaid","Advance must be between zero and the estimate.");
            if(job.ExpectedDate.Date<DateTime.Today) throw new ValidationException("ExpectedDate","Expected date cannot be in the past.");
            return _repository.Create(job,_user);
        }
        public void ChangeStatus(int id,string next,string remarks,byte[] version)
        {
            Access.Require(_user,"Admin","Counter","Technician");
            _repository.ChangeStatus(id,next,Validator.Required(remarks,"Remarks",200),version,_user);
        }
    }
}
