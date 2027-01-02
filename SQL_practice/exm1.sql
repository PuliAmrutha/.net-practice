use StudentDB;
select * from Students;
select stu_name,salary,
       CASE 
           WHEN salary>=1000000 THEN 'High'
           WHEN salary>=70000 THEN 'Medium'
           ELSE 'Low'
        END as Salary_Category
FROM Students;
--CREATE FUNCTION dbo.getAnnualSalaryy(
--    @MonthlySalary DECIMAL(10,2),
--    @bonus INT
--)
--RETURNS DECIMAL(12,2)
--AS
--BEGIN
--    RETURN (@MonthlySalary * 12) * (1 + @bonus / 100.0);
--END;
--SELECT stu_name,
--       salary,
--       dbo.getAnnualSalaryy(salary,bonus) AS AnnualSalary
--FROM Students;
CREATE FUNCTION dbo.getCalculateBonus
(
    @MonthlySalary DECIMAL(10,2),
    @BonusSalary DECIMAL(5,2)
)
RETURNS DECIMAL(15,2)
AS
BEGIN
    RETURN @MonthlySalary / @BonusSalary + @MonthlySalary;
END;
SELECT stu_name,
       salary,
       dbo.getCalculateBonus(salary, 5) AS AnnualSalary
FROM Students;
use BankDB;
select * from Branches;
create function dbo.getbrances(
--@Branchnames int
--)
--return TABLE
--as
--return (
--select branchID,manager from Branches where branchName=@Branchnames);
--select * from dbo.getbrances(
use BankDB;
SELECT * FROM Accounts;
CREATE PROCEDURE getAllEmployees
AS
BEGIN
    SELECT * FROM Accounts ;
END;
EXEC getAllEmployees;
CREATE PROCEDURE getAccount
AS
BEGIN
    SELECT b.branchName, b.IFSCcode,a.holderName from  Accounts a Inner join Branches b on a.bankId=b.bankID;
END;
exec getAccount;
select * from Branches;
CREATE PROCEDURE getAcc
@AccountId int
AS
BEGIN
    SELECT * from Accounts where bankId=@AccountId
END;
exec getAcc @AccountId=101;
select * from Branches;
CREATE PROCEDURE AddAccounts
    @accountNo INT,
    @holderName VARCHAR(50),
    @phone VARCHAR(15),
    @bankId INT,
    @branchId INT
AS
BEGIN
    INSERT INTO Accounts(accountNo, holderName, phone, bankId, branchId)
    VALUES (@accountNo, @holderName, @phone, @bankId, @branchId);
END;
select * from Accounts;
EXEC AddAccounts
    1008, 'Amrutha', '9876543210', 103, 201;
select * from Accounts;
