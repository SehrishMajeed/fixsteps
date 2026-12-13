using System.Data;
using FixSteps.Models;

namespace FixSteps.DAL
{
    public sealed class DeviceRepository
    {
        public DataTable Search(string search)
        {
            return DbHelper.Table(@"SELECT d.DeviceID,d.CustomerID,c.FullName AS Customer,d.Brand,d.Model,d.Color,d.IMEI,d.AccessoriesLeft,d.ConditionNotes
                FROM Devices d JOIN Customers c ON c.CustomerID=d.CustomerID
                WHERE c.FullName LIKE @search OR d.IMEI LIKE @search OR d.Brand LIKE @search OR d.Model LIKE @search ORDER BY d.DeviceID DESC", DbHelper.Parameter("@search","%"+search+"%"));
        }
        public int Save(Device device)
        {
            string sql = device.DeviceID == 0
                ? "INSERT INTO Devices(CustomerID,Brand,Model,Color,IMEI,AccessoriesLeft,ConditionNotes) OUTPUT INSERTED.DeviceID VALUES(@customer,@brand,@model,@color,@imei,@accessories,@notes)"
                : "UPDATE Devices SET CustomerID=@customer,Brand=@brand,Model=@model,Color=@color,IMEI=@imei,AccessoriesLeft=@accessories,ConditionNotes=@notes OUTPUT INSERTED.DeviceID WHERE DeviceID=@id";
            return System.Convert.ToInt32(DbHelper.Scalar(sql,DbHelper.Parameter("@id",device.DeviceID),DbHelper.Parameter("@customer",device.CustomerID),DbHelper.Parameter("@brand",device.Brand),DbHelper.Parameter("@model",device.Model),DbHelper.Parameter("@color",device.Color),DbHelper.Parameter("@imei",device.IMEI),DbHelper.Parameter("@accessories",device.AccessoriesLeft),DbHelper.Parameter("@notes",device.ConditionNotes)));
        }
        public void Delete(int id) { DbHelper.Execute("DELETE FROM Devices WHERE DeviceID=@id",DbHelper.Parameter("@id",id)); }
    }
}
