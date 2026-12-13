using System.Data;

namespace FixSteps.DAL
{
    public sealed class OverviewRepository
    {
        public DataTable Dashboard()
        {
            return DbHelper.Table(@"SELECT
                (SELECT COUNT(*) FROM RepairJobs WHERE ReceivedDate>=CONVERT(date,GETDATE())) AS ReceivedToday,
                (SELECT COUNT(*) FROM RepairJobs WHERE Status='In Repair') AS InRepair,
                (SELECT COUNT(*) FROM RepairJobs WHERE Status='Ready for Pickup') AS ReadyForPickup,
                (SELECT COUNT(*) FROM RepairJobs WHERE Status='Delivered' AND DeliveredDate>=DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)) AS DeliveredThisMonth,
                (SELECT COUNT(*) FROM Products WHERE IsActive=1 AND QtyInStock<=ReorderLevel) AS LowStock");
        }
        public DataTable Notifications() { return DbHelper.Table("SELECT n.NotificationID,j.JobNo,n.Message,n.IsRead,n.CreatedAt FROM Notifications n JOIN RepairJobs j ON j.JobID=n.JobID ORDER BY n.NotificationID DESC"); }
        public void MarkRead(int id) { DbHelper.Execute("UPDATE Notifications SET IsRead=1 WHERE NotificationID=@id",DbHelper.Parameter("@id",id)); }
    }
}
