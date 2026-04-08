USE LiteCommerceDB;
GO

UPDATE Employees
SET Password = 'e10adc3949ba59abbe56e057f20f883e'
WHERE Password = '123456';
GO

UPDATE Customers
SET Password = 'e10adc3949ba59abbe56e057f20f883e'
WHERE Password = '123456';
GO
