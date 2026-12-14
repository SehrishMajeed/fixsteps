-- Fictional presentation records for FixStepsShowcase only. Never run on shop data.
USE FixStepsShowcase;
GO
IF DB_NAME() <> N'FixStepsShowcase' THROW 51001, 'Showcase database only.', 1;
IF EXISTS (SELECT 1 FROM RepairJobs) THROW 51002, 'Showcase already populated.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO Devices(CustomerID,Brand,Model,Color,IMEI,AccessoriesLeft,ConditionNotes)
VALUES
((SELECT CustomerID FROM Customers WHERE Phone='+923000000001'),N'Apple',N'iPhone 13',N'Midnight','490154203237518',N'Protective case',N'Cracked display; touch responsive'),
((SELECT CustomerID FROM Customers WHERE Phone='+923000000002'),N'Samsung',N'Galaxy A52',N'Black','356938035643809',N'Charger',N'Battery drains quickly'),
((SELECT CustomerID FROM Customers WHERE Phone='+923000000003'),N'Xiaomi',N'Redmi Note 11',N'Blue','352099001761481',N'None',N'Display flickers after drop'),
((SELECT CustomerID FROM Customers WHERE Phone='+923000000004'),N'Apple',N'iPhone 12',N'White','353918050381538',N'Case',N'Battery service warning');

DECLARE @year INT=YEAR(GETDATE());
INSERT INTO JobNumberCounters(YearNumber,LastNumber) VALUES(@year,4);
INSERT INTO RepairJobs(JobNo,DeviceID,CustomerID,ReportedIssue,Diagnosis,EstimatedCost,FinalCost,AdvancePaid,Status,AssignedTo,ReceivedDate,ExpectedDate,DeliveredDate)
SELECT CONCAT('FS-R-',@year,'-0001'),d.DeviceID,d.CustomerID,N'Cracked display',N'Display assembly replacement required',8500,8500,1000,N'Ready for Pickup',2,DATEADD(day,-2,GETDATE()),DATEADD(day,1,CONVERT(date,GETDATE())),NULL FROM Devices d WHERE d.IMEI='490154203237518'
UNION ALL
SELECT CONCAT('FS-R-',@year,'-0002'),d.DeviceID,d.CustomerID,N'Battery drains quickly',N'Battery capacity below service threshold',4200,NULL,0,N'In Repair',2,DATEADD(day,-1,GETDATE()),DATEADD(day,2,CONVERT(date,GETDATE())),NULL FROM Devices d WHERE d.IMEI='356938035643809'
UNION ALL
SELECT CONCAT('FS-R-',@year,'-0003'),d.DeviceID,d.CustomerID,N'Display flickers after drop',NULL,5200,NULL,0,N'Received',2,GETDATE(),DATEADD(day,3,CONVERT(date,GETDATE())),NULL FROM Devices d WHERE d.IMEI='352099001761481'
UNION ALL
SELECT CONCAT('FS-R-',@year,'-0004'),d.DeviceID,d.CustomerID,N'Battery service warning',N'Replaced worn battery and checked charging',3900,3900,500,N'Delivered',2,DATEADD(day,-5,GETDATE()),DATEADD(day,-1,CONVERT(date,GETDATE())),DATEADD(day,-1,GETDATE()) FROM Devices d WHERE d.IMEI='353918050381538';

INSERT INTO RepairStatusLog(JobID,OldStatus,NewStatus,Remarks,ChangedBy,ChangedAt)
SELECT j.JobID,NULL,N'Received',N'Device checked in at counter',1,j.ReceivedDate FROM RepairJobs j;
INSERT INTO RepairStatusLog(JobID,OldStatus,NewStatus,Remarks,ChangedBy)
SELECT j.JobID,N'Received',N'Diagnosing',N'Initial inspection completed',2 FROM RepairJobs j WHERE j.Status<>N'Received';
INSERT INTO RepairStatusLog(JobID,OldStatus,NewStatus,Remarks,ChangedBy)
SELECT j.JobID,N'Diagnosing',N'In Repair',N'Part replacement started',2 FROM RepairJobs j WHERE j.Status IN (N'In Repair',N'Ready for Pickup',N'Delivered');
INSERT INTO RepairStatusLog(JobID,OldStatus,NewStatus,Remarks,ChangedBy)
SELECT j.JobID,N'In Repair',N'Ready for Pickup',N'Functional checks passed',2 FROM RepairJobs j WHERE j.Status IN (N'Ready for Pickup',N'Delivered');
INSERT INTO RepairStatusLog(JobID,OldStatus,NewStatus,Remarks,ChangedBy)
SELECT j.JobID,N'Ready for Pickup',N'Delivered',N'Paid and collected',1 FROM RepairJobs j WHERE j.Status=N'Delivered';
INSERT INTO Notifications(JobID,Message)
SELECT JobID,JobNo+N' is ready for pickup' FROM RepairJobs WHERE Status=N'Ready for Pickup';

INSERT INTO RepairParts(JobID,ProductID,Qty,UnitPrice)
SELECT j.JobID,p.ProductID,1,6500 FROM RepairJobs j CROSS JOIN Products p WHERE j.Status=N'Ready for Pickup' AND p.SKU=N'DEMO-001';
INSERT INTO RepairParts(JobID,ProductID,Qty,UnitPrice)
SELECT j.JobID,p.ProductID,1,2900 FROM RepairJobs j CROSS JOIN Products p WHERE j.Status=N'Delivered' AND p.SKU=N'DEMO-006';
UPDATE Products SET QtyInStock=QtyInStock-1 WHERE SKU IN (N'DEMO-001',N'DEMO-006');
INSERT INTO StockLog(ProductID,ChangeQty,Reason,RefID,ChangedBy)
SELECT rp.ProductID,-rp.Qty,N'Repair use',rp.JobID,2 FROM RepairParts rp;

INSERT INTO Sales(ReceiptNo,CustomerID,JobID,SubTotal,Discount,Total,PaymentMethod,SoldBy,AdvanceApplied,AmountPaid)
SELECT CONCAT('RCP-',@year,'-0001'),CustomerID,JobID,8500,0,8500,N'Cash',1,1000,2500 FROM RepairJobs WHERE Status=N'Ready for Pickup';
INSERT INTO Sales(ReceiptNo,CustomerID,JobID,SubTotal,Discount,Total,PaymentMethod,SoldBy,AdvanceApplied,AmountPaid)
SELECT CONCAT('RCP-',@year,'-0002'),CustomerID,JobID,3900,0,3900,N'Cash',1,500,3400 FROM RepairJobs WHERE Status=N'Delivered';
INSERT INTO SaleItems(SaleID,ProductID,Qty,UnitPrice,LineTotal)
SELECT s.SaleID,rp.ProductID,1,rp.UnitPrice,rp.UnitPrice FROM Sales s JOIN RepairParts rp ON rp.JobID=s.JobID;

INSERT INTO Sales(ReceiptNo,SubTotal,Discount,Total,PaymentMethod,SoldBy,AdvanceApplied,AmountPaid)
VALUES(CONCAT('RCP-',@year,'-0003'),1450,0,1450,N'Cash',3,0,1450);
INSERT INTO SaleItems(SaleID,ProductID,Qty,UnitPrice,LineTotal)
SELECT s.SaleID,p.ProductID,1,1450,1450 FROM Sales s CROSS JOIN Products p WHERE s.ReceiptNo=CONCAT('RCP-',@year,'-0003') AND p.SKU=N'DEMO-003';
UPDATE Products SET QtyInStock=QtyInStock-1 WHERE SKU=N'DEMO-003';
INSERT INTO StockLog(ProductID,ChangeQty,Reason,RefID,ChangedBy)
SELECT p.ProductID,-1,N'Accessory sale',s.SaleID,3 FROM Products p CROSS JOIN Sales s WHERE p.SKU=N'DEMO-003' AND s.ReceiptNo=CONCAT('RCP-',@year,'-0003');
UPDATE Products SET SKU=CASE SKU
    WHEN N'DEMO-001' THEN N'DSP-IP13'
    WHEN N'DEMO-002' THEN N'BAT-GA52'
    WHEN N'DEMO-003' THEN N'CHG-USB20'
    WHEN N'DEMO-004' THEN N'CAS-CLEAR'
    WHEN N'DEMO-005' THEN N'DSP-RN11'
    WHEN N'DEMO-006' THEN N'BAT-IP12'
    WHEN N'DEMO-007' THEN N'CAB-USBC'
    WHEN N'DEMO-008' THEN N'CAS-SHOCK'
    WHEN N'DEMO-009' THEN N'DSP-GS21'
    WHEN N'DEMO-010' THEN N'BAT-RN10'
    ELSE SKU END WHERE SKU LIKE N'DEMO-%';
COMMIT;
GO
