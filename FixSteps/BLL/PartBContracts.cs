using System.Windows.Forms;

namespace FixSteps.BLL
{
    // Part B services plug into the shared shell through this contract.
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
