create database StudentDB;
use StudentDB;
-------------DDL----------------------------------
create table Students ( Id int primary key ,stu_name varchar(20),email varchar(30),salary INT);
create table Emp(Id int);
create table Dept(Id int);

alter table Students add gender varchar(10);
alter table Students add PhoneNO varchar(10);
alter table Students drop column PhoneNO;
drop table Emp;
truncate table Dept;
-----------------DML------------------------------
insert into Students values (1,'AmruthaReddy','amrutha@gmail.com',1000000);
INSERT INTO Students VALUES
(2, 'Sai', 'sai@gmail.com', 50000),
(3, 'Ravi', 'ravi@gmail.com', 60000),
(4, 'Suresh', 'suresh@gmail.com', 75000),
(5, 'Priya', 'priya@gmail.com', 80000),
(6, 'Anusha', 'anusha@gmail.com', 90000);
update Students set salary=15000000 where salary=1000000;
delete from Students where stu_name='Ravi';
---------------------DQL----------------------------
select * from Dept;

---------------------DCL(data Control Language)---------------
create user user1 without LOGIN; 
grant select on students to user1;
revoke select on students from user1;
----------------------TCL--------------------------------------
begin transaction
update Students set stu_name='Brahmareddy' where stu_name='Suresh';
commit;
BEGIN TRANSACTION;
UPDATE Students
SET stu_name = 'Brahmareddy'
WHERE Id = 4;
ROLLBACK;
select * from Students;
begin transaction
update Students set stu_name='Pavani' where stu_name='Anusha';
commit;
UPDATE Students
SET stu_name = 'Puli'
WHERE Id = 4;
BEGIN TRANSACTION;
UPDATE Students
SET stu_name = 'Puli'
WHERE Id = 4;
ROLLBACK;
select * from Students;
-- Before update
SELECT * FROM Students WHERE Id = 2;

BEGIN TRANSACTION;

UPDATE Students
SET salary = 90000
WHERE Id = 2;

-- After update
SELECT * FROM Students WHERE Id = 2;

ROLLBACK TRANSACTION;

-- After rollback
SELECT * FROM Students WHERE Id = 2;
----------clustered index-------------
CREATE CLUSTERED INDEX idx_salary
ON Students(salary,Id);
EXEC sp_helpindex 'Students';
select * from Students;