-- Fresh databases only. Existing databases are never overwritten.
USE master;
GO
IF DB_ID(N'FixStepsDB') IS NOT NULL
    THROW 51000, 'FixStepsDB already exists. Stop: use a reviewed migration instead.', 1;
CREATE DATABASE FixStepsDB;
GO
USE FixStepsDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
CREATE TABLE Users(
  UserID INT IDENTITY PRIMARY KEY, FullName NVARCHAR(60) NOT NULL,
  Username NVARCHAR(30) NOT NULL UNIQUE, PasswordHash NVARCHAR(256) NOT NULL,
  Role NVARCHAR(15) NOT NULL CHECK (Role IN ('Admin','Technician','Counter')),
  IsActive BIT NOT NULL DEFAULT 1);
CREATE TABLE Customers(
  CustomerID INT IDENTITY PRIMARY KEY, FullName NVARCHAR(60) NOT NULL,
  Phone NVARCHAR(15) NOT NULL UNIQUE, Email NVARCHAR(80) NULL,
  Address NVARCHAR(150) NULL, CreatedAt DATETIME NOT NULL DEFAULT GETDATE());
CREATE TABLE Devices(
  DeviceID INT IDENTITY PRIMARY KEY,
  CustomerID INT NOT NULL REFERENCES Customers(CustomerID),
  Brand NVARCHAR(40) NOT NULL, Model NVARCHAR(40) NOT NULL, Color NVARCHAR(20) NULL,
  IMEI CHAR(15) NOT NULL UNIQUE, AccessoriesLeft NVARCHAR(150) NULL, ConditionNotes NVARCHAR(200) NULL,
  RegisteredAt DATETIME NOT NULL DEFAULT GETDATE());
CREATE TABLE RepairJobs(
  JobID INT IDENTITY PRIMARY KEY, JobNo NVARCHAR(20) NOT NULL UNIQUE,
  DeviceID INT NOT NULL REFERENCES Devices(DeviceID),
  CustomerID INT NOT NULL REFERENCES Customers(CustomerID),
  ReportedIssue NVARCHAR(250) NOT NULL, Diagnosis NVARCHAR(250) NULL,
  EstimatedCost DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (EstimatedCost >= 0),
  FinalCost DECIMAL(10,2) NULL, AdvancePaid DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (AdvancePaid >= 0),
  Status NVARCHAR(25) NOT NULL DEFAULT 'Received',
  AssignedTo INT NULL REFERENCES Users(UserID),
  ReceivedDate DATETIME NOT NULL DEFAULT GETDATE(),
  ExpectedDate DATE NULL, DeliveredDate DATETIME NULL);
CREATE TABLE RepairStatusLog(
  LogID INT IDENTITY PRIMARY KEY, JobID INT NOT NULL REFERENCES RepairJobs(JobID),
  OldStatus NVARCHAR(25) NULL, NewStatus NVARCHAR(25) NOT NULL, Remarks NVARCHAR(200) NULL,
  ChangedBy INT NULL REFERENCES Users(UserID), ChangedAt DATETIME NOT NULL DEFAULT GETDATE());
CREATE TABLE Notifications(
  NotificationID INT IDENTITY PRIMARY KEY, JobID INT NOT NULL REFERENCES RepairJobs(JobID),
  Message NVARCHAR(250) NOT NULL, IsRead BIT NOT NULL DEFAULT 0,
  CreatedAt DATETIME NOT NULL DEFAULT GETDATE());
CREATE TABLE Categories(
  CategoryID INT IDENTITY PRIMARY KEY, Name NVARCHAR(40) NOT NULL UNIQUE,
  ItemType NVARCHAR(12) NOT NULL CHECK (ItemType IN ('SparePart','Accessory')));
CREATE TABLE Suppliers(
  SupplierID INT IDENTITY PRIMARY KEY, Name NVARCHAR(60) NOT NULL,
  Phone NVARCHAR(15) NULL, Address NVARCHAR(150) NULL);
CREATE TABLE Products(
  ProductID INT IDENTITY PRIMARY KEY, SKU NVARCHAR(20) NOT NULL UNIQUE,
  Name NVARCHAR(80) NOT NULL,
  CategoryID INT NOT NULL REFERENCES Categories(CategoryID),
  SupplierID INT NULL REFERENCES Suppliers(SupplierID),
  CostPrice DECIMAL(10,2) NOT NULL CHECK (CostPrice >= 0),
  SalePrice DECIMAL(10,2) NOT NULL CHECK (SalePrice >= 0),
  QtyInStock INT NOT NULL DEFAULT 0 CHECK (QtyInStock >= 0),
  ReorderLevel INT NOT NULL DEFAULT 5 CHECK (ReorderLevel >= 0),
  IsActive BIT NOT NULL DEFAULT 1);
CREATE TABLE RepairParts(
  RepairPartID INT IDENTITY PRIMARY KEY, JobID INT NOT NULL REFERENCES RepairJobs(JobID),
  ProductID INT NOT NULL REFERENCES Products(ProductID),
  Qty INT NOT NULL CHECK (Qty > 0), UnitPrice DECIMAL(10,2) NOT NULL);
CREATE TABLE Sales(
  SaleID INT IDENTITY PRIMARY KEY, ReceiptNo NVARCHAR(20) NOT NULL UNIQUE,
  CustomerID INT NULL REFERENCES Customers(CustomerID),
  JobID INT NULL REFERENCES RepairJobs(JobID),
  SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
  SubTotal DECIMAL(10,2) NOT NULL, Discount DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Discount >= 0),
  Total DECIMAL(10,2) NOT NULL, PaymentMethod NVARCHAR(15) NOT NULL DEFAULT 'Cash',
  SoldBy INT NULL REFERENCES Users(UserID));
CREATE TABLE SaleItems(
  SaleItemID INT IDENTITY PRIMARY KEY, SaleID INT NOT NULL REFERENCES Sales(SaleID),
  ProductID INT NOT NULL REFERENCES Products(ProductID),
  Qty INT NOT NULL CHECK (Qty > 0), UnitPrice DECIMAL(10,2) NOT NULL, LineTotal DECIMAL(10,2) NOT NULL);
CREATE TABLE StockLog(
  StockLogID INT IDENTITY PRIMARY KEY, ProductID INT NOT NULL REFERENCES Products(ProductID),
  ChangeQty INT NOT NULL, Reason NVARCHAR(40) NOT NULL, RefID INT NULL,
  ChangedBy INT NULL REFERENCES Users(UserID), ChangedAt DATETIME NOT NULL DEFAULT GETDATE());

ALTER TABLE Devices ADD CONSTRAINT UQ_DeviceOwner UNIQUE(DeviceID, CustomerID);
ALTER TABLE RepairJobs ADD CONSTRAINT FK_RepairDeviceOwner FOREIGN KEY(DeviceID,CustomerID) REFERENCES Devices(DeviceID,CustomerID);
ALTER TABLE RepairJobs ADD CONSTRAINT CK_RepairAdvance CHECK(AdvancePaid <= EstimatedCost);
ALTER TABLE RepairJobs ADD CONSTRAINT CK_RepairFinal CHECK(FinalCost IS NULL OR FinalCost >= 0);
ALTER TABLE RepairJobs ADD CONSTRAINT CK_RepairStatus CHECK(Status IN ('Received','Diagnosing','Waiting for Parts','In Repair','Ready for Pickup','Delivered','Cancelled','Unrepairable'));
ALTER TABLE Devices ADD CONSTRAINT CK_IMEIDigits CHECK(IMEI NOT LIKE '%[^0-9]%' AND LEN(IMEI)=15);
ALTER TABLE Customers ADD CONSTRAINT CK_NormalizedPhone CHECK(LEN(Phone)=13 AND Phone LIKE '+923%' AND SUBSTRING(Phone,2,12) NOT LIKE '%[^0-9]%');
ALTER TABLE RepairJobs ADD RowVersion ROWVERSION;
ALTER TABLE Sales ADD AdvanceApplied DECIMAL(10,2) NOT NULL DEFAULT 0, AmountPaid DECIMAL(10,2) NOT NULL DEFAULT 0;
ALTER TABLE Sales ADD CONSTRAINT CK_SaleTotals CHECK(SubTotal >= 0 AND Discount <= SubTotal AND Total = SubTotal-Discount AND AdvanceApplied >= 0 AND AdvanceApplied <= Total AND AmountPaid >= 0 AND AmountPaid <= Total-AdvanceApplied);
CREATE UNIQUE INDEX UX_RepairBill ON Sales(JobID) WHERE JobID IS NOT NULL;
ALTER TABLE RepairJobs ADD CONSTRAINT UQ_JobCustomer UNIQUE(JobID,CustomerID);
ALTER TABLE Sales ADD CONSTRAINT FK_SaleRepairOwner FOREIGN KEY(JobID,CustomerID) REFERENCES RepairJobs(JobID,CustomerID);
ALTER TABLE Sales ADD CONSTRAINT CK_RepairBillCustomer CHECK(JobID IS NULL OR CustomerID IS NOT NULL);
ALTER TABLE RepairParts ADD CONSTRAINT CK_RepairPartPrice CHECK(UnitPrice >= 0);
ALTER TABLE SaleItems ADD CONSTRAINT CK_SaleItemTotal CHECK(UnitPrice >= 0 AND LineTotal = Qty*UnitPrice);
-- Part B must supply one stable operation id per logical stock mutation, including retries.
ALTER TABLE StockLog ADD OperationID UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID();
CREATE UNIQUE INDEX UX_StockOperation ON StockLog(OperationID,ProductID);
CREATE INDEX IX_JobsStatus ON RepairJobs(Status,ReceivedDate);
CREATE INDEX IX_JobsCustomer ON RepairJobs(CustomerID);
CREATE INDEX IX_HistoryJob ON RepairStatusLog(JobID,LogID);
CREATE INDEX IX_UnreadNotifications ON Notifications(IsRead,NotificationID);
CREATE TABLE JobNumberCounters(YearNumber INT PRIMARY KEY, LastNumber INT NOT NULL CHECK(LastNumber >= 0));
COMMIT;
GO
