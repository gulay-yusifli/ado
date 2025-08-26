CREATE DATABASE User1
GO

USE User1;
GO

CREATE TABLE User1 (
    Id INT PRIMARY KEY IDENTITY(1,1),
    [UserName] NVARCHAR(50) UNIQUE NOT NULL,
    [Password] NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Age INT,
    Gender BIT -- 1: kişi, 0: qadın
)

GO


INSERT INTO User1 (UserName, [Password], FirstName, LastName, Age, Gender)
VALUES 
('elayusifli', '7777', 'Elay', 'Yusifli', 21, 1),
('julyusifli', '5555', 'Gulay', 'Yusifli', 18, 0);
GO