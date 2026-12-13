using System.Windows.Forms;

namespace FixSteps.BLL
{
    // Implement in Part B. The shell displays a pending state until integration.
    public interface IPartBModule
    {
        Form CreateInventoryForm();
        Form CreateSalesForm();
        Form CreateReportsForm();
        Form CreateRepairBillForm(int jobId);
        bool UseInRepair(int jobId, int productId, int quantity, System.Guid operationId);
        int GetLowStockCount();
        decimal GetTodaySalesTotal();
    }
}
