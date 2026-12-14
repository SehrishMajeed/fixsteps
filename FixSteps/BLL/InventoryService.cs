using System;
using System.Data;
using System.Text.RegularExpressions;
using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class InventoryService
    {
        private readonly UserSession _user;
        private readonly InventoryRepository _repository = new InventoryRepository();

        public InventoryService(UserSession user) { _user = user; }

        public DataTable Categories() { Access.Require(_user, "Admin", "Counter", "Technician"); return _repository.Categories(); }
        public DataTable Suppliers() { Access.Require(_user, "Admin", "Counter", "Technician"); return _repository.Suppliers(); }

        public DataTable Products(string search, int? categoryId = null, bool lowStockOnly = false)
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.Products(search, categoryId, lowStockOnly);
        }

        public int SaveProduct(int id, string sku, string name, int categoryId, int? supplierId,
            decimal costPrice, decimal sellingPrice, int stockQty, int reorderLevel)
        {
            Access.Require(_user, "Admin", "Counter");
            sku = Validator.Required(sku, "SKU", 20).ToUpperInvariant();
            if (!Regex.IsMatch(sku, @"^[A-Z0-9-]{3,20}$"))
                throw new ValidationException("SKU", "SKU must be 3–20 letters, numbers, or hyphens.");
            name = Validator.Required(name, "Name", 100);
            if (categoryId <= 0) throw new ValidationException("CategoryID", "Select a category.");
            if (costPrice < 0 || sellingPrice < 0)
                throw new ValidationException("SellingPrice", "Prices cannot be negative.");
            if (stockQty < 0 || reorderLevel < 0)
                throw new ValidationException("StockQty", "Quantities cannot be negative.");

            return _repository.SaveProduct(id, sku, name, categoryId, supplierId, costPrice, sellingPrice, stockQty, reorderLevel);
        }

        public void DeleteProduct(int id)
        {
            Access.Require(_user, "Admin", "Counter");
            _repository.DeleteProduct(id);
        }

        public void AdjustStock(int productId, int changeQty, string reason, int? refId, Guid operationId)
        {
            Access.Require(_user, "Admin", "Counter");
            if (changeQty == 0) throw new ValidationException("ChangeQty", "Adjustment quantity cannot be zero.");
            reason = Validator.Required(reason, "Reason", 40);
            _repository.AdjustStock(productId, changeQty, reason, refId, _user.UserID, operationId);
        }

        public DataTable StockHistory(int? productId = null)
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.StockHistory(productId);
        }

        public int LowStockCount()
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.LowStockCount();
        }
    }
}
