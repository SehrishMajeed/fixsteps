using System.Data;
using FixSteps.DAL;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class OverviewService
    {
        private readonly UserSession _user;
        private readonly OverviewRepository _repository=new OverviewRepository();
        public OverviewService(UserSession user) { _user=user; }
        public DataTable Dashboard() { Access.Require(_user,"Admin","Counter","Technician"); return _repository.Dashboard(); }
        public DataTable Notifications() { Access.Require(_user,"Admin","Counter","Technician"); return _repository.Notifications(); }
        public void MarkRead(int id) { Access.Require(_user,"Admin","Counter","Technician"); _repository.MarkRead(id); }
    }
}
