using System.Collections.Generic;
using System.Data;
using System.Linq;
using FixSteps.Models;

namespace FixSteps.DAL
{
    public sealed class CustomerRepository
    {
        public List<Customer> Search(string text)
        {
            return DbHelper.Table("SELECT CustomerID,FullName,Phone,Email,Address FROM Customers WHERE FullName LIKE @search OR Phone LIKE @search OR Email LIKE @search ORDER BY FullName", DbHelper.Parameter("@search", "%" + text + "%"))
                .AsEnumerable().Select(row => new Customer { CustomerID = (int)row["CustomerID"], FullName = (string)row["FullName"], Phone = (string)row["Phone"], Email = row["Email"].ToString(), Address = row["Address"].ToString() }).ToList();
        }
        public int Save(Customer customer)
        {
            string sql = customer.CustomerID == 0
                ? "INSERT INTO Customers(FullName,Phone,Email,Address) OUTPUT INSERTED.CustomerID VALUES(@name,@phone,@email,@address)"
                : "UPDATE Customers SET FullName=@name,Phone=@phone,Email=@email,Address=@address OUTPUT INSERTED.CustomerID WHERE CustomerID=@id";
            return System.Convert.ToInt32(DbHelper.Scalar(sql, DbHelper.Parameter("@id",customer.CustomerID), DbHelper.Parameter("@name",customer.FullName), DbHelper.Parameter("@phone",customer.Phone), DbHelper.Parameter("@email",customer.Email), DbHelper.Parameter("@address",customer.Address)));
        }
        public void Delete(int id) { DbHelper.Execute("DELETE FROM Customers WHERE CustomerID=@id", DbHelper.Parameter("@id",id)); }
    }
}
