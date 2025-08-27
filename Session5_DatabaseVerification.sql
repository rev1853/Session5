select * from INFORMATION_SCHEMA.TABLES;

select count(*) as [Rows] from Customers;
select count(*) as [Rows] from LoyaltyProgram;
select count(*) as [Rows] from OrderItems;
select count(*) as [Rows] from Orders;
select count(*) as [Rows] from Products;
select count(*) as [Rows] from Promotions;
select count(*) as [Rows] from QuantityBasedRuleDetails;

select top(5) * from Customers;
select top(5) * from LoyaltyProgram;
select top(5) * from OrderItems;
select top(5) * from Orders;
select top(5) * from Products;
select top(5) * from Promotions;
select top(5) * from QuantityBasedRuleDetails;


select * from Promotions where StartDate > EndDate;

select * from LoyaltyProgram where Points > 0;
