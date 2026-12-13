using System;

namespace FixSteps.Models
{
    public sealed class UserSession
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }
    public sealed class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
    public sealed class Device
    {
        public int DeviceID { get; set; }
        public int CustomerID { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string IMEI { get; set; }
        public string AccessoriesLeft { get; set; }
        public string ConditionNotes { get; set; }
    }
    public sealed class RepairJob
    {
        public int JobID { get; set; }
        public int DeviceID { get; set; }
        public string ReportedIssue { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal AdvancePaid { get; set; }
        public DateTime ExpectedDate { get; set; }
        public int? AssignedTo { get; set; }
    }
}
