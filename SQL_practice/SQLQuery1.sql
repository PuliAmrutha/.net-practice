CREATE DATABASE BankDB;
USE BankDB;

CREATE TABLE Banks (
    bankId INT PRIMARY KEY,
    name VARCHAR(50),
    establishedDate DATE
);

CREATE TABLE Branches (
    branchID INT PRIMARY KEY,
    branchName VARCHAR(50),
    IFSCcode VARCHAR(20),
    BankId INT,
    manager VARCHAR(50),
    FOREIGN KEY (BankId) REFERENCES Banks(bankId)
);

CREATE TABLE Accounts (
    accountNo INT PRIMARY KEY,
    holderName VARCHAR(50),
    phone VARCHAR(15),
    bankId INT,
    branchId INT,
    FOREIGN KEY (bankId) REFERENCES Banks(bankId),
    FOREIGN KEY (branchId) REFERENCES Branches(branchID)
);




INSERT INTO Banks (bankId, name, establishedDate)
VALUES
(101, 'APGB', '2006-06-01'),
(102, 'SBI', '1955-07-01'),
(103, 'HDFC', '1994-08-01');



INSERT INTO Branches
(branchID, branchName, IFSCcode, BankId, manager)
VALUES
(201, 'Vijayawada', 'APGB001', 101, 'Sai'),
(202, 'Gudivada', 'SBI002', 102, 'Ravi'),
(203, 'Bangalore', 'HDFC003', 103, 'Surya'),
(204, 'Kochi', 'APGB004', 101, 'Suresh');


INSERT INTO Accounts
(accountNo, holderName, phone, bankId, branchId)
VALUES
(1001, 'Sai', '9876543210', 101, 201),
(1002, 'Ravi', '9876543211', 102, 202),
(1003, 'Surya', '9876543212', 103, 203),
(1004, 'Suresh', '9876543213', 101, 204);


SELECT * FROM Banks;

SELECT * FROM Branches;

SELECT * FROM Accounts;