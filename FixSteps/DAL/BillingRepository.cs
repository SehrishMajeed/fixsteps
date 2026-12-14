using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace FixSteps.DAL
{
    public sealed class SaleLineItem
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get { return Qty * UnitPrice; } }
    }

    public sealed class BillingRepository
    {
        private static string NextReceiptNo(SqlConnection c, SqlTransaction tx)
        {
            int year = DateTime.Today.Year;
            using (var cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(CAST(RIGHT(ReceiptNo, 4) AS INT)), 0) + 1
                  FROM Sales WHERE ReceiptNo LIKE @prefix", c, tx))
            {
                cmd.Parameters.AddWithValue("@prefix", "RCP-" + year + "-%");
                int next = Convert.ToInt32(cmd.ExecuteScalar());
                return string.Format("RCP-{0}-{1:D4}", year, next);
            }
        }

        public bool UseInRepair(int jobId, int productId, int qty, int userId, Guid operationId)
        {
            using (var c = DbHelper.Open())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    using (var job = new SqlCommand("SELECT Status FROM RepairJobs WHERE JobID=@job", c, tx))
                    {
                        job.Parameters.AddWithValue("@job", jobId);
                        var status = job.ExecuteScalar() as string;
                        if (status == null || status == "Delivered" || status == "Cancelled" || status == "Unrepairable")
                            throw new FixSteps.Helpers.ValidationException("JobID", "Parts can only be used on an active repair.");
                    }
                    using (var check = new SqlCommand("SELECT COUNT(1) FROM StockLog WHERE OperationID=@op AND ProductID=@p", c, tx))
                    {
                        check.Parameters.AddWithValue("@op", operationId);
                        check.Parameters.AddWithValue("@p", productId);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            tx.Commit();
                            return false;
                        }
                    }

                    decimal unitPrice;
                    using (var getPrice = new SqlCommand("SELECT SalePrice FROM Products WHERE ProductID=@p", c, tx))
                    {
                        getPrice.Parameters.AddWithValue("@p", productId);
                        object scalar = getPrice.ExecuteScalar();
                        if (scalar == null) throw new InvalidOperationException("Product not found.");
                        unitPrice = Convert.ToDecimal(scalar);
                    }

                    using (var upd = new SqlCommand(
                        "UPDATE Products SET QtyInStock = QtyInStock - @q WHERE ProductID=@p AND QtyInStock >= @q", c, tx))
                    {
                        upd.Parameters.AddWithValue("@q", qty);
                        upd.Parameters.AddWithValue("@p", productId);
                        if (upd.ExecuteNonQuery() == 0)
                            throw new FixSteps.Helpers.ValidationException("Qty", "Insufficient stock for this repair part.");
                    }

                    using (var log = new SqlCommand(
                        @"INSERT INTO StockLog(ProductID, ChangeQty, Reason, RefID, ChangedBy, OperationID)
                          VALUES(@p, @negQ, 'Repair', @job, @u, @op)", c, tx))
                    {
                        log.Parameters.AddWithValue("@p", productId);
                        log.Parameters.AddWithValue("@negQ", -qty);
                        log.Parameters.AddWithValue("@job", jobId);
                        log.Parameters.AddWithValue("@u", userId);
                        log.Parameters.AddWithValue("@op", operationId);
                        log.ExecuteNonQuery();
                    }

                    using (var rp = new SqlCommand(
                        "INSERT INTO RepairParts(JobID, ProductID, Qty, UnitPrice) VALUES(@job, @p, @q, @price)", c, tx))
                    {
                        rp.Parameters.AddWithValue("@job", jobId);
                        rp.Parameters.AddWithValue("@p", productId);
                        rp.Parameters.AddWithValue("@q", qty);
                        rp.Parameters.AddWithValue("@price", unitPrice);
                        rp.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public int CreateAccessorySale(int? customerId, decimal discount, decimal amountPaid, string paymentMethod,
            int userId, IList<SaleLineItem> items, Guid operationId)
        {
            using (var c = DbHelper.Open())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    decimal subTotal = 0m;
                    foreach (var item in items) subTotal += item.LineTotal;
                    decimal total = subTotal - discount;
                    string receiptNo = NextReceiptNo(c, tx);

                    int saleId;
                    using (var ins = new SqlCommand(
                        @"INSERT INTO Sales(ReceiptNo, CustomerID, JobID, SubTotal, Discount, Total, AdvanceApplied, AmountPaid, PaymentMethod, SoldBy)
                          VALUES(@rcp, @cust, NULL, @sub, @disc, @tot, 0, @paid, @method, @u);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", c, tx))
                    {
                        ins.Parameters.AddWithValue("@rcp", receiptNo);
                        ins.Parameters.AddWithValue("@cust", (object)customerId ?? DBNull.Value);
                        ins.Parameters.AddWithValue("@sub", subTotal);
                        ins.Parameters.AddWithValue("@disc", discount);
                        ins.Parameters.AddWithValue("@tot", total);
                        ins.Parameters.AddWithValue("@paid", amountPaid);
                        ins.Parameters.AddWithValue("@method", paymentMethod);
                        ins.Parameters.AddWithValue("@u", userId);
                        saleId = Convert.ToInt32(ins.ExecuteScalar());
                    }

                    foreach (var item in items)
                    {
                        using (var upd = new SqlCommand(
                            "UPDATE Products SET QtyInStock = QtyInStock - @q WHERE ProductID=@p AND QtyInStock >= @q", c, tx))
                        {
                            upd.Parameters.AddWithValue("@q", item.Qty);
                            upd.Parameters.AddWithValue("@p", item.ProductID);
                            if (upd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Insufficient stock for " + item.Name + ".");
                        }

                        using (var log = new SqlCommand(
                            @"INSERT INTO StockLog(ProductID, ChangeQty, Reason, RefID, ChangedBy, OperationID)
                              VALUES(@p, @negQ, 'Sale', @sale, @u, @op)", c, tx))
                        {
                            log.Parameters.AddWithValue("@p", item.ProductID);
                            log.Parameters.AddWithValue("@negQ", -item.Qty);
                            log.Parameters.AddWithValue("@sale", saleId);
                            log.Parameters.AddWithValue("@u", userId);
                            log.Parameters.AddWithValue("@op", operationId);
                            log.ExecuteNonQuery();
                        }

                        using (var si = new SqlCommand(
                            @"INSERT INTO SaleItems(SaleID, ProductID, Qty, UnitPrice, LineTotal)
                              VALUES(@sale, @p, @q, @price, @line)", c, tx))
                        {
                            si.Parameters.AddWithValue("@sale", saleId);
                            si.Parameters.AddWithValue("@p", item.ProductID);
                            si.Parameters.AddWithValue("@q", item.Qty);
                            si.Parameters.AddWithValue("@price", item.UnitPrice);
                            si.Parameters.AddWithValue("@line", item.LineTotal);
                            si.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    return saleId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public int CreateRepairBill(int jobId, decimal laborCharge, decimal discount, decimal amountPaid, string paymentMethod, int userId)
        {
            using (var c = DbHelper.Open())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    int customerId;
                    decimal advancePaid;
                    using (var jobCmd = new SqlCommand("SELECT CustomerID, AdvancePaid, Status FROM RepairJobs WHERE JobID=@job", c, tx))
                    {
                        jobCmd.Parameters.AddWithValue("@job", jobId);
                        using (var r = jobCmd.ExecuteReader())
                        {
                            if (!r.Read()) throw new InvalidOperationException("Repair job not found.");
                            customerId = r.GetInt32(0);
                            advancePaid = r.GetDecimal(1);
                            if (r.GetString(2) != "Ready for Pickup")
                                throw new FixSteps.Helpers.ValidationException("JobID", "A repair must be ready for pickup before billing.");
                        }
                    }

                    decimal partsTotal;
                    using (var partsCmd = new SqlCommand("SELECT ISNULL(SUM(Qty * UnitPrice), 0) FROM RepairParts WHERE JobID=@job", c, tx))
                    {
                        partsCmd.Parameters.AddWithValue("@job", jobId);
                        partsTotal = Convert.ToDecimal(partsCmd.ExecuteScalar());
                    }

                    decimal subTotal = laborCharge + partsTotal;
                    decimal total = subTotal - discount;
                    decimal advanceApplied = Math.Min(advancePaid, total);
                    string receiptNo = NextReceiptNo(c, tx);

                    using (var updJob = new SqlCommand("UPDATE RepairJobs SET FinalCost=@tot WHERE JobID=@job", c, tx))
                    {
                        updJob.Parameters.AddWithValue("@tot", total);
                        updJob.Parameters.AddWithValue("@job", jobId);
                        updJob.ExecuteNonQuery();
                    }

                    int saleId;
                    using (var ins = new SqlCommand(
                        @"INSERT INTO Sales(ReceiptNo, CustomerID, JobID, SubTotal, Discount, Total, AdvanceApplied, AmountPaid, PaymentMethod, SoldBy)
                          VALUES(@rcp, @cust, @job, @sub, @disc, @tot, @adv, @paid, @method, @u);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", c, tx))
                    {
                        ins.Parameters.AddWithValue("@rcp", receiptNo);
                        ins.Parameters.AddWithValue("@cust", customerId);
                        ins.Parameters.AddWithValue("@job", jobId);
                        ins.Parameters.AddWithValue("@sub", subTotal);
                        ins.Parameters.AddWithValue("@disc", discount);
                        ins.Parameters.AddWithValue("@tot", total);
                        ins.Parameters.AddWithValue("@adv", advanceApplied);
                        ins.Parameters.AddWithValue("@paid", amountPaid);
                        ins.Parameters.AddWithValue("@method", paymentMethod);
                        ins.Parameters.AddWithValue("@u", userId);
                        saleId = Convert.ToInt32(ins.ExecuteScalar());
                    }

                    tx.Commit();
                    return saleId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public decimal SettleBalance(int saleId)
        {
            using (var c = DbHelper.Open())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    decimal balance;
                    using (var read = new SqlCommand(
                        "SELECT Total-AdvanceApplied-AmountPaid FROM Sales WITH (UPDLOCK, ROWLOCK) WHERE SaleID=@id", c, tx))
                    {
                        read.Parameters.AddWithValue("@id", saleId);
                        var value = read.ExecuteScalar();
                        if (value == null) throw new FixSteps.Helpers.ValidationException("SaleID", "Select a saved receipt.");
                        balance = Convert.ToDecimal(value);
                    }
                    if (balance <= 0)
                        throw new FixSteps.Helpers.ValidationException("SaleID", "This receipt is already fully paid.");
                    using (var update = new SqlCommand(
                        "UPDATE Sales SET AmountPaid=Total-AdvanceApplied WHERE SaleID=@id", c, tx))
                    {
                        update.Parameters.AddWithValue("@id", saleId);
                        update.ExecuteNonQuery();
                    }
                    tx.Commit();
                    return balance;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public DataTable SalesList(DateTime? from, DateTime? to)
        {
            const string sql = @"SELECT s.SaleID, s.ReceiptNo, s.SaleDate,
                ISNULL(c.FullName, 'Walk-in Customer') AS Customer,
                ISNULL(j.JobNo, '—') AS JobNo,
                s.SubTotal, s.Discount, s.Total, s.AdvanceApplied, s.AmountPaid,
                (s.Total - s.AdvanceApplied - s.AmountPaid) AS BalanceDue,
                s.PaymentMethod
                FROM Sales s
                LEFT JOIN Customers c ON c.CustomerID = s.CustomerID
                LEFT JOIN RepairJobs j ON j.JobID = s.JobID
                WHERE (@from IS NULL OR CAST(s.SaleDate AS DATE) >= @from)
                  AND (@to IS NULL OR CAST(s.SaleDate AS DATE) <= @to)
                ORDER BY s.SaleID DESC";
            return DbHelper.Table(sql,
                new SqlParameter("@from", from.HasValue ? (object)from.Value.Date : DBNull.Value),
                new SqlParameter("@to", to.HasValue ? (object)to.Value.Date : DBNull.Value));
        }

        public DataRow GetSale(int saleId)
        {
            const string sql = @"SELECT s.*, ISNULL(c.FullName, 'Walk-in Customer') AS Customer,
                ISNULL(c.Phone, '—') AS Phone, ISNULL(j.JobNo, '') AS JobNo,
                ISNULL(d.Brand + ' ' + d.Model, '') AS Device
                FROM Sales s
                LEFT JOIN Customers c ON c.CustomerID = s.CustomerID
                LEFT JOIN RepairJobs j ON j.JobID = s.JobID
                LEFT JOIN Devices d ON d.DeviceID = j.DeviceID
                WHERE s.SaleID = @id";
            var dt = DbHelper.Table(sql, new SqlParameter("@id", saleId));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        public DataTable SaleItems(int saleId)
        {
            const string sql = @"SELECT p.SKU, p.Name AS Item, si.Qty, si.UnitPrice, si.LineTotal
                FROM SaleItems si
                JOIN Products p ON p.ProductID = si.ProductID
                WHERE si.SaleID = @id
                UNION ALL
                SELECT p.SKU, p.Name AS Item, rp.Qty, rp.UnitPrice,
                       CAST(rp.Qty * rp.UnitPrice AS DECIMAL(10,2)) AS LineTotal
                FROM Sales s
                JOIN RepairParts rp ON rp.JobID = s.JobID
                JOIN Products p ON p.ProductID = rp.ProductID
                WHERE s.SaleID = @id";
            return DbHelper.Table(sql, new SqlParameter("@id", saleId));
        }

        public decimal TodaySalesTotal()
        {
            return Convert.ToDecimal(DbHelper.Scalar(
                "SELECT ISNULL(SUM(Total), 0) FROM Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)"));
        }
    }
}
