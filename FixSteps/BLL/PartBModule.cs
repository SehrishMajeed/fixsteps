using System;
using System.Windows.Forms;
using FixSteps.Forms.PartB;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class PartBModule : IPartBModule
    {
        private readonly UserSession _user;
        private readonly InventoryService _inventory;
        private readonly BillingService _billing;

        public PartBModule(UserSession user)
        {
            _user = user;
            _inventory = new InventoryService(user);
            _billing = new BillingService(user);
        }

        public Form CreateInventoryForm() { return new InventoryForm(_user); }
        public Form CreateSalesForm() { return new SalesBillingForm(_user); }
        public Form CreateReportsForm() { return new ReportsForm(_user); }
        public Form CreateRepairBillForm(int jobId) { return new SalesBillingForm(_user, jobId); }
        public bool UseInRepair(int jobId, int productId, int quantity, Guid operationId) { return _billing.UseInRepair(jobId, productId, quantity, operationId); }
        public int GetLowStockCount() { return _inventory.LowStockCount(); }
        public decimal GetTodaySalesTotal() { return _billing.TodaySalesTotal(); }
    }
}
