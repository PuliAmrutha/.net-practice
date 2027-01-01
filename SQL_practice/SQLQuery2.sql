use BankDB;

select * from Accounts;
INSERT INTO Accounts
VALUES
(1005, 'Puli', 98765432, NULL, NULL),
(1006, 'Amrutha', 98765432, NULL, NULL),
(1007, 'reddy', 98765432, NULL, NULL);
EXEC sp_help 'Accounts';
------Inner join------------
select a.holderName , b.name from Banks b INNER JOIN Accounts a ON b.bankId=a.bankId;
-------Left Join-----
select a.holderName , b.name from Banks b left join Accounts a ON b.bankId=a.bankId;
-------Right Join-------
select a.holderName , b.name from Banks b Right join Accounts a ON b.bankId=a.bankId;
--------FULLl Outer Join------------
select a.holderName , b.name from Banks b full outer join Accounts a ON b.bankId=a.bankId;
--------cross Join-----------
select a.holderName , b.name from Banks b cross join Accounts a;

----------Aggregate functions-----------
select sum(bankId) as Total  from Banks;
select * from Banks;
SELECT
    d.DeptName,
    SUM(e.Salary) AS TOTAL_SALARY
FROM EMPLOYEES e
INNER JOIN DEPARTMENTS d
    ON e.DeptID = d.DeptID
GROUP BY d.DeptName
HAVING SUM(e.Salary) > 2000000;