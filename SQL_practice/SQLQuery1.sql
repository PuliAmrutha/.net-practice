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