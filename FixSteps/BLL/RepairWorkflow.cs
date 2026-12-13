using System.Collections.Generic;
using System.Linq;

namespace FixSteps.BLL
{
    public static class RepairWorkflow
    {
        public static readonly string[] Statuses = { "Received","Diagnosing","Waiting for Parts","In Repair","Ready for Pickup","Delivered","Cancelled","Unrepairable" };
        private static readonly Dictionary<string,string[]> Allowed = new Dictionary<string,string[]>
        {
            {"Received",new[]{"Diagnosing","Cancelled"}},
            {"Diagnosing",new[]{"Waiting for Parts","In Repair","Cancelled","Unrepairable"}},
            {"Waiting for Parts",new[]{"In Repair","Cancelled","Unrepairable"}},
            {"In Repair",new[]{"Ready for Pickup","Cancelled","Unrepairable"}},
            {"Ready for Pickup",new[]{"Delivered"}},
            {"Delivered",new string[0]}, {"Cancelled",new string[0]}, {"Unrepairable",new string[0]}
        };
        public static string[] Next(string status) { return Allowed.ContainsKey(status) ? Allowed[status].ToArray() : new string[0]; }
        public static bool CanMove(string from,string to) { return Next(from).Contains(to); }
    }
}
