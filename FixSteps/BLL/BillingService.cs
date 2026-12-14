using System;
using System.Collections.Generic;
using System.Data;
using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class BillingService
    {
        private readonly UserSession _user;
        private readonly BillingRepository _repository = new BillingRepository();

        public BillingService(UserSession user) { _user = user; }

        public bool UseInRepair(int jobId, int productId, int qty, Guid operationId)
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            if (qty <= 0) throw new ValidationException("Qty", "Quantity must be greater than zero.");
            return _repository.UseInRepair(jobId, productId, qty, _user.UserID, operationId);
        }

        public int CreateAccessorySale(int? customerId, decimal discount, decimal amountPaid, string paymentMethod,
            IList<SaleLineItem> items, Guid operationId)
        {
            Access.Require(_user, "Admin", "Counter");
            if (items == null || items.Count == 0)
                throw new ValidationException("Items", "Add at least one product to the cart.");
            decimal subTotal = 0m;
            foreach (var item in items)
            {
                if (item.Qty <= 0) throw new ValidationException("Qty", "Item quantity must be positive.");
                subTotal += item.LineTotal;
            }
            if (discount < 0 || discount > subTotal)
                throw new ValidationException("Discount", "Discount must be between Rs. 0 and the subtotal.");
            decimal total = subTotal - discount;
            if (amountPaid < 0 || amountPaid > total)
                throw new ValidationException("AmountPaid", "Amount paid must be between Rs. 0 and the total.");
            paymentMethod = Validator.Required(paymentMethod, "PaymentMethod", 15);
            return _repository.CreateAccessorySale(customerId, discount, amountPaid, paymentMethod, _user.UserID, items, operationId);
        }

        public int CreateRepairBill(int jobId, decimal laborCharge, decimal discount, decimal amountPaid, string paymentMethod)
        {
            Access.Require(_user, "Admin", "Counter");
            if (laborCharge < 0) throw new ValidationException("LaborCharge", "Labor charge cannot be negative.");
            if (discount < 0) throw new ValidationException("Discount", "Discount cannot be negative.");
            if (amountPaid < 0) throw new ValidationException("AmountPaid", "Amount paid cannot be negative.");
            paymentMethod = Validator.Required(paymentMethod, "PaymentMethod", 15);
            return _repository.CreateRepairBill(jobId, laborCharge, discount, amountPaid, paymentMethod, _user.UserID);
        }

        public DataTable SalesList(DateTime? from = null, DateTime? to = null)
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.SalesList(from, to);
        }

        public decimal SettleBalance(int saleId)
        {
            Access.Require(_user, "Admin", "Counter");
            return _repository.SettleBalance(saleId);
        }

        public DataRow GetSale(int saleId)
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.GetSale(saleId);
        }

        public DataTable SaleItems(int saleId)
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.SaleItems(saleId);
        }

        public decimal TodaySalesTotal()
        {
            Access.Require(_user, "Admin", "Counter", "Technician");
            return _repository.TodaySalesTotal();
        }
    }
}
