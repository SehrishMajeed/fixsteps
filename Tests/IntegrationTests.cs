using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using FixSteps.BLL;
using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

internal static class IntegrationTests
{
    private static void Reject(Action action,string name)
    {
        bool rejected=false;
        try { action(); } catch(ValidationException) { rejected=true; } catch(SqlException) { rejected=true; } catch(UnauthorizedAccessException) { rejected=true; }
        Program.Check(rejected,name);
    }
    public static void Run()
    {
        using(var connection=DbHelper.Open()) Program.Check(connection.Database.StartsWith("FixStepsTests_"),"Isolated test database guard");
        var auth=new AuthService();
        var admin=auth.Login("admin","FixSteps!Demo26");
        Program.Check(admin!=null && admin.Role=="Admin","SQL login using SqlDataReader");
        Program.Check(auth.Login("admin","wrong")==null,"Reject incorrect login");
        Program.Check(auth.Login("' OR 1=1 --","anything")==null,"Parameterized login");
        var counter=auth.Login("counter","FixSteps!Demo26");
        var technician=auth.Login("technician","FixSteps!Demo26");
        var customers=new CustomerService(admin); var devices=new DeviceService(admin); var repairs=new RepairService(admin);
        var customer=new Customer { FullName="Integration Demo",Phone="0311-7654321",Email="integration@example.invalid",Address="Fictional test address" };
        customer.CustomerID=customers.Save(customer);
        Program.Check(customers.Search("Integration Demo").Single().Phone=="+923117654321","Customer create/read and normalized persistence");
        customer.FullName="Updated Integration"; customers.Save(customer);
        Program.Check(customers.Search("Updated Integration").Count==1,"Customer update/search");
        Reject(()=>customers.Save(new Customer { FullName="Duplicate Demo",Phone="+92 311 7654321" }),"Duplicate normalized phone rejected");
        Reject(()=>customers.Save(new Customer { FullName="##",Phone="123" }),"Invalid customer rejected");
        Program.Check(customers.Search("' OR 1=1 --").Count==0,"Parameterized customer search");
        Reject(()=>new CustomerService(technician).Save(customer),"Technician customer-write permission denied");
        var device=new Device { CustomerID=customer.CustomerID,Brand="Demo",Model="Test phone",IMEI="490154203237518",Color="Black",AccessoriesLeft="Case",ConditionNotes="Cracked display" };
        device.DeviceID=devices.Save(device);
        Program.Check(devices.Search(device.IMEI).Rows.Count==1,"Device create/read");
        device.Color="Blue"; devices.Save(device);
        Program.Check(devices.Search(device.IMEI).Rows[0]["Color"].ToString()=="Blue","Device update");
        Reject(()=>devices.Save(new Device { CustomerID=customer.CustomerID,Brand="Demo",Model="Duplicate",IMEI=device.IMEI }),"Duplicate IMEI rejected");
        Reject(()=>devices.Save(new Device { CustomerID=customer.CustomerID,Brand="Demo",Model="Invalid",IMEI="123" }),"Invalid IMEI rejected");
        var job=new RepairJob { DeviceID=device.DeviceID,ReportedIssue="Synthetic screen replacement",EstimatedCost=5000,AdvancePaid=500,ExpectedDate=DateTime.Today.AddDays(2),AssignedTo=technician.UserID };
        string number=repairs.Create(job); var record=repairs.Search(number,"",null,null).Rows[0]; int id=(int)record["JobID"];
        Program.Check(number.StartsWith("FS-R-"+DateTime.Now.Year+"-") && record["Status"].ToString()=="Received","Sequential repair identifier and initial status");
        Program.Check(repairs.History(id).Rows.Count==1,"Initial repair history");
        Reject(()=>repairs.Create(job),"Second active repair for device rejected");
        Reject(()=>repairs.ChangeStatus(id,"Delivered","Skip test",(byte[])record["RowVersion"]),"Illegal workflow transition rejected");
        Program.Check(repairs.History(id).Rows.Count==1,"Failed transition leaves history unchanged");
        Reject(()=>new RepairService(counter).ChangeStatus(id,"Diagnosing","Role test",(byte[])record["RowVersion"]),"Counter technical transition denied");
        var stale=(byte[])record["RowVersion"];
        new RepairService(technician).ChangeStatus(id,"Diagnosing","Testing diagnosis",stale);
        Reject(()=>repairs.ChangeStatus(id,"In Repair","Stale update",stale),"Stale status update rejected");
        foreach(var next in new[]{"Waiting for Parts","In Repair","Ready for Pickup"})
        { record=repairs.Get(id); repairs.ChangeStatus(id,next,"Synthetic transition test",(byte[])record["RowVersion"]); }
        record=repairs.Get(id);
        Program.Check(repairs.History(id).Rows.Count==5,"All allowed transitions recorded");
        var overview=new OverviewService(admin); var notifications=overview.Notifications();
        Program.Check(notifications.Rows.Count==4,"One notification per status transition");
        overview.MarkRead((int)notifications.Rows[0]["NotificationID"]);
        Program.Check((bool)overview.Notifications().Rows[0]["IsRead"],"Notification mark-read persistence");
        Reject(()=>repairs.ChangeStatus(id,"Delivered","Unpaid delivery",(byte[])record["RowVersion"]),"Unbilled delivery rejected");
        Program.Check(repairs.Get(id)["Status"].ToString()=="Ready for Pickup" && repairs.History(id).Rows.Count==5,"Unpaid delivery transaction rolls back");
        Reject(()=>customers.Delete(customer.CustomerID),"Customer with devices protected from deletion");
        Reject(()=>devices.Delete(device.DeviceID),"Device with repair history protected from deletion");
        device.CustomerID=1; Reject(()=>devices.Save(device),"Device ownership cannot contradict repair history");
        Reject(()=>DbHelper.Execute("UPDATE Products SET QtyInStock=-1 WHERE ProductID=1"),"Negative stock database constraint");
        Reject(()=>DbHelper.Execute("INSERT INTO RepairJobs(JobNo,DeviceID,CustomerID,ReportedIssue) VALUES('INVALID-OWNER',@device,1,'test')",DbHelper.Parameter("@device",device.DeviceID)),"Mismatched repair customer/device rejected by database");
        DbHelper.Execute("INSERT INTO Sales(ReceiptNo,CustomerID,JobID,SubTotal,Discount,Total,AdvanceApplied,AmountPaid) VALUES('TEST-BILL',@customer,@job,5000,0,5000,500,4500)",DbHelper.Parameter("@customer",customer.CustomerID),DbHelper.Parameter("@job",id));
        Reject(()=>DbHelper.Execute("INSERT INTO Sales(ReceiptNo,CustomerID,JobID,SubTotal,Discount,Total) VALUES('TEST-DUPLICATE',@customer,@job,5000,0,5000)",DbHelper.Parameter("@customer",customer.CustomerID),DbHelper.Parameter("@job",id)),"Duplicate repair billing database constraint");
        record=repairs.Get(id); repairs.ChangeStatus(id,"Delivered","Paid test fixture bill",(byte[])record["RowVersion"]);
        Program.Check(repairs.Get(id)["Status"].ToString()=="Delivered","Paid delivery contract works with test-only Part B fixture");
        Reject(()=>repairs.ChangeStatus(id,"In Repair","Reopen closed job",(byte[])repairs.Get(id)["RowVersion"]),"Terminal state cannot reopen");
        string second=repairs.Create(job);
        Program.Check(int.Parse(second.Split('-').Last())==int.Parse(number.Split('-').Last())+1,"Next repair number increments without failed-intake gap");
        var secondRow=repairs.Search(second,"",null,null).Rows[0]; int secondId=(int)secondRow["JobID"];
        repairs.ChangeStatus(secondId,"Cancelled","Synthetic cancellation",(byte[])secondRow["RowVersion"]);
        Program.Check(repairs.Get(secondId)["Status"].ToString()=="Cancelled","Cancellation workflow");
        var disposable=new Customer { FullName="Disposable Demo",Phone="0321-9876543" }; disposable.CustomerID=customers.Save(disposable);
        var temporary=new Device { CustomerID=disposable.CustomerID,Brand="Demo",Model="Temporary",IMEI="356938035643809" }; temporary.DeviceID=devices.Save(temporary);
        devices.Delete(temporary.DeviceID); customers.Delete(disposable.CustomerID);
        Program.Check(customers.Search("Disposable Demo").Count==0 && devices.Search(temporary.IMEI).Rows.Count==0,"Unlinked customer/device delete");
        Program.Check((int)overview.Dashboard().Rows[0]["DeliveredThisMonth"]==1,"Dashboard matches persisted delivery");
        // Open new services/connections: no shared in-memory repository state.
        Program.Check(new RepairService(admin).Search(number,"Delivered",null,null).Rows.Count==1,"Persistence across new service and SQL connections");

        // Part B: Inventory, Stock, Billing & IPartBModule integration
        var inv=new InventoryService(admin);
        var bill=new BillingService(admin);
        var partB=new PartBModule(admin);
        int catId=(int)inv.Categories().Rows[0]["CategoryID"];
        int supId=(int)inv.Suppliers().Rows[0]["SupplierID"];
        int prodId=inv.SaveProduct(0,"PART-B-001","OLED Screen Demo",catId,supId,2500m,4000m,5,3);
        Program.Check(inv.Products("PART-B-001").Rows.Count==1,"Inventory product create/read");
        inv.AdjustStock(prodId,3,"Restock",null,Guid.NewGuid());
        Program.Check((int)inv.Products("PART-B-001").Rows[0]["QtyInStock"]==8,"Stock adjustment increases quantity");
        Reject(()=>inv.AdjustStock(prodId,-100,"Bad deduction",null,Guid.NewGuid()),"Insufficient stock rejected");
        int lowBefore=partB.GetLowStockCount();
        inv.AdjustStock(prodId,-6,"Used",null,Guid.NewGuid());
        Program.Check(partB.GetLowStockCount()>=lowBefore,"Low-stock alert count reflects reorder threshold");
        Reject(()=>partB.UseInRepair(secondId,prodId,1,Guid.NewGuid()),"Cancelled repair cannot consume stock");
        Reject(()=>bill.CreateRepairBill(secondId,500m,0m,500m,"Cash"),"Cancelled repair cannot be billed");
        var thirdNumber=repairs.Create(job);
        int billableJobId=(int)repairs.Search(thirdNumber,"",null,null).Rows[0]["JobID"];
        foreach(var next in new[]{"Diagnosing","In Repair","Ready for Pickup"})
        { var current=repairs.Get(billableJobId); repairs.ChangeStatus(billableJobId,next,"Billing test",(byte[])current["RowVersion"]); }
        Guid opId=Guid.NewGuid();
        Program.Check(partB.UseInRepair(billableJobId,prodId,1,opId),"UseInRepair deducts stock once");
        Program.Check(!partB.UseInRepair(billableJobId,prodId,1,opId),"Duplicate operationId prevents double stock deduction");
        int accSaleId=bill.CreateAccessorySale(customer.CustomerID,0m,4000m,"Cash",new[]{new FixSteps.DAL.SaleLineItem{ProductID=prodId,Name="OLED Screen Demo",Qty=1,UnitPrice=4000m}},Guid.NewGuid());
        Program.Check((decimal)bill.GetSale(accSaleId)["Total"]==4000m,"Accessory sale computes accurate total");
        Program.Check(bill.SaleItems(accSaleId).Rows.Count==1,"Accessory receipt lists sold product");
        int repairBillId=bill.CreateRepairBill(billableJobId,500m,0m,500m,"Cash");
        Program.Check(bill.SaleItems(repairBillId).Rows.Count==1 && (decimal)bill.SaleItems(repairBillId).Rows[0]["LineTotal"]==4000m,"Repair receipt lists consumed part and price");
        Reject(()=>repairs.ChangeStatus(billableJobId,"Delivered","Still owing",(byte[])repairs.Get(billableJobId)["RowVersion"]),"Partially paid repair cannot be delivered");
        Reject(()=>new BillingService(technician).SettleBalance(repairBillId),"Technician cannot collect balance");
        Program.Check(new BillingService(counter).SettleBalance(repairBillId)==3500m,"Counter collects outstanding repair balance");
        Program.Check((decimal)bill.GetSale(repairBillId)["AmountPaid"]==4000m,"Settlement persists on original receipt");
        Reject(()=>bill.SettleBalance(repairBillId),"Duplicate balance settlement rejected");
        var paidJob=repairs.Get(billableJobId);
        repairs.ChangeStatus(billableJobId,"Delivered","Paid and collected",(byte[])paidJob["RowVersion"]);
        Program.Check(repairs.Get(billableJobId)["Status"].ToString()=="Delivered","Settled repair can be delivered");
        Program.Check(partB.GetTodaySalesTotal()>=4000m,"TodaySalesTotal reflects persisted sales");
        Reject(()=>bill.CreateRepairBill(id,1000m,0m,1000m,"Cash"),"Duplicate repair bill rejected");
    }
}
