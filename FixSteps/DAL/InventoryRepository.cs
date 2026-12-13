using System;
using System.Data;
using System.Data.SqlClient;

namespace FixSteps.DAL
{
    public sealed class InventoryRepository
    {
        public DataTable Categories()
        {
            return DbHelper.Table("SELECT CategoryID, Name FROM Categories ORDER BY Name");
        }

        public DataTable Suppliers()
        {
            return DbHelper.Table("SELECT SupplierID, Name FROM Suppliers ORDER BY Name");
        }

        public DataTable Products(string search, int? categoryId, bool lowStockOnly)
        {
            const string sql = @"SELECT p.ProductID, p.SKU, p.Name, c.Name AS Category, s.Name AS Supplier,
                p.CategoryID, p.SupplierID, p.CostPrice, p.SalePrice, p.QtyInStock, p.ReorderLevel,
                CASE WHEN p.QtyInStock = 0 THEN 'Out of Stock'
                     WHEN p.QtyInStock <= p.ReorderLevel THEN 'Low Stock'
                     ELSE 'In Stock' END AS StockStatus
                FROM Products p
                JOIN Categories c ON c.CategoryID = p.CategoryID
                LEFT JOIN Suppliers s ON s.SupplierID = p.SupplierID
                WHERE (@q = '' OR p.SKU LIKE @like OR p.Name LIKE @like OR c.Name LIKE @like)
                  AND (@cat IS NULL OR p.CategoryID = @cat)
                  AND (@low = 0 OR p.QtyInStock <= p.ReorderLevel)
                ORDER BY p.Name";
            string q = (search ?? "").Trim();
            return DbHelper.Table(sql,
                new SqlParameter("@q", q),
                new SqlParameter("@like", "%" + q + "%"),
                new SqlParameter("@cat", (object)categoryId ?? DBNull.Value),
                new SqlParameter("@low", lowStockOnly ? 1 : 0));
        }

        public int SaveProduct(int id, string sku, string name, int categoryId, int? supplierId,
            decimal costPrice, decimal sellingPrice, int stockQty, int reorderLevel)
        {
            if (id == 0)
            {
                const string insertSql = @"INSERT INTO Products(SKU, Name, CategoryID, SupplierID, CostPrice, SalePrice, QtyInStock, ReorderLevel)
                    VALUES(@sku, @name, @cat, @sup, @cost, @sell, @qty, @reorder);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return Convert.ToInt32(DbHelper.Scalar(insertSql,
                    new SqlParameter("@sku", sku),
                    new SqlParameter("@name", name),
                    new SqlParameter("@cat", categoryId),
                    new SqlParameter("@sup", (object)supplierId ?? DBNull.Value),
                    new SqlParameter("@cost", costPrice),
                    new SqlParameter("@sell", sellingPrice),
                    new SqlParameter("@qty", stockQty),
                    new SqlParameter("@reorder", reorderLevel)));
            }

            const string updateSql = @"UPDATE Products SET SKU=@sku, Name=@name, CategoryID=@cat, SupplierID=@sup,
                CostPrice=@cost, SalePrice=@sell, ReorderLevel=@reorder WHERE ProductID=@id";
            DbHelper.Execute(updateSql,
                new SqlParameter("@id", id),
                new SqlParameter("@sku", sku),
                new SqlParameter("@name", name),
                new SqlParameter("@cat", categoryId),
                new SqlParameter("@sup", (object)supplierId ?? DBNull.Value),
                new SqlParameter("@cost", costPrice),
                new SqlParameter("@sell", sellingPrice),
                new SqlParameter("@reorder", reorderLevel));
            return id;
        }

        public void DeleteProduct(int id)
        {
            DbHelper.Execute("DELETE FROM Products WHERE ProductID=@id", new SqlParameter("@id", id));
        }

        public void AdjustStock(int productId, int changeQty, string reason, int? refId, int userId, Guid operationId)
        {
            using (var c = DbHelper.Open())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    using (var check = new SqlCommand("SELECT COUNT(1) FROM StockLog WHERE OperationID=@op AND ProductID=@p", c, tx))
                    {
                        check.Parameters.AddWithValue("@op", operationId);
                        check.Parameters.AddWithValue("@p", productId);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            tx.Commit();
                            return;
                        }
                    }

                    using (var upd = new SqlCommand(
                        "UPDATE Products SET QtyInStock = QtyInStock + @q WHERE ProductID=@p AND QtyInStock + @q >= 0", c, tx))
                    {
                        upd.Parameters.AddWithValue("@q", changeQty);
                        upd.Parameters.AddWithValue("@p", productId);
                        if (upd.ExecuteNonQuery() == 0)
                            throw new FixSteps.Helpers.ValidationException("ChangeQty", "Insufficient stock or product not found.");
                    }

                    using (var log = new SqlCommand(
                        @"INSERT INTO StockLog(ProductID, ChangeQty, Reason, RefID, ChangedBy, OperationID)
                          VALUES(@p, @q, @r, @ref, @u, @op)", c, tx))
                    {
                        log.Parameters.AddWithValue("@p", productId);
                        log.Parameters.AddWithValue("@q", changeQty);
                        log.Parameters.AddWithValue("@r", reason);
                        log.Parameters.AddWithValue("@ref", (object)refId ?? DBNull.Value);
                        log.Parameters.AddWithValue("@u", userId);
                        log.Parameters.AddWithValue("@op", operationId);
                        log.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public DataTable StockHistory(int? productId)
        {
            const string sql = @"SELECT l.StockLogID, p.SKU, p.Name AS Product, l.ChangeQty, l.Reason,
                ISNULL(u.FullName, 'System') AS ChangedBy, l.ChangedAt
                FROM StockLog l
                JOIN Products p ON p.ProductID = l.ProductID
                LEFT JOIN Users u ON u.UserID = l.ChangedBy
                WHERE (@p IS NULL OR l.ProductID = @p)
                ORDER BY l.StockLogID DESC";
            return DbHelper.Table(sql, new SqlParameter("@p", (object)productId ?? DBNull.Value));
        }

        public int LowStockCount()
        {
            return Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(1) FROM Products WHERE QtyInStock <= ReorderLevel"));
        }
    }
}
