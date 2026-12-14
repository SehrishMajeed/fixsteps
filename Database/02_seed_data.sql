USE FixStepsDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
-- Fictional local setup accounts; change their passwords before using shop data.
INSERT INTO Users(FullName,Username,PasswordHash,Role) VALUES(N'Shop Manager',N'admin',N'pbkdf2-sha256$210000$55aDyCJ5TcvySbyI5A1MbA==$iGnwKq2DsiQz5eLrnGAOqVOyi/5gaP4sRxBlevPA+Gc=',N'Admin');
INSERT INTO Users(FullName,Username,PasswordHash,Role) VALUES(N'Repair Technician',N'technician',N'pbkdf2-sha256$210000$FzNeLpYZSHVTCkjAkpstbw==$RzRkpSF9U6hkuCatGLKlExIoGOVUC1tJkBVCFYEiAMw=',N'Technician');
INSERT INTO Users(FullName,Username,PasswordHash,Role) VALUES(N'Counter Associate',N'counter',N'pbkdf2-sha256$210000$Y9hNQ6Cgwo7hr1k3Rwn5sg==$c6bjEqc/cbw9ZnfW+fqcT0B3C6X8GT9qvTlwwZvbW2A=',N'Counter');
INSERT INTO Customers(FullName,Phone,Email,Address) VALUES(N'Amina Khalid',N'+923000000001',N'amina@example.invalid',N'Fictional Model Town address');
INSERT INTO Customers(FullName,Phone,Email,Address) VALUES(N'Bilal Raza',N'+923000000002',N'bilal@example.invalid',N'Fictional Satellite Town address');
INSERT INTO Customers(FullName,Phone,Email,Address) VALUES(N'Hina Farooq',N'+923000000003',N'hina@example.invalid',N'Fictional Civil Lines address');
INSERT INTO Customers(FullName,Phone,Email,Address) VALUES(N'Omar Shah',N'+923000000004',N'omar@example.invalid',N'Fictional Service Road address');
INSERT INTO Customers(FullName,Phone,Email,Address) VALUES(N'Sara Nadeem',N'+923000000005',N'sara@example.invalid',N'Fictional Canal View address');
INSERT INTO Categories(Name,ItemType) VALUES(N'Screens','SparePart'),(N'Batteries','SparePart'),(N'Chargers','Accessory'),(N'Cases','Accessory');
INSERT INTO Suppliers(Name,Phone,Address) VALUES(N'Northside Parts Supply',N'+923009999999',N'Fictional wholesale address');
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-001',N'iPhone 13 display assembly',1,1,4500,6500,1,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-002',N'Galaxy A52 battery',2,1,1600,2400,2,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-003',N'USB-C 20W wall charger',3,1,950,1450,8,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-004',N'Clear protective case',4,1,300,600,12,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-005',N'Redmi Note 11 display',1,1,2800,4100,4,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-006',N'iPhone 12 battery',2,1,1900,2900,6,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-007',N'Braided USB-C cable',3,1,400,800,9,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-008',N'Shockproof phone case',4,1,450,900,7,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-009',N'Galaxy S21 display',1,1,6200,8500,2,3);
INSERT INTO Products(SKU,Name,CategoryID,SupplierID,CostPrice,SalePrice,QtyInStock,ReorderLevel) VALUES(N'DEMO-010',N'Redmi Note 10 battery',2,1,1250,2000,5,3);
COMMIT;
