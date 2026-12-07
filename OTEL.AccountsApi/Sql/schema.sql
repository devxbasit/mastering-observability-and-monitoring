--CREATE DATABASE Accounts
--GO

--  CREATE TABLE Accounts (
--      AccountId UNIQUEIDENTIFIER NOT NULL,
--      Balance DECIMAL NOT NULL
--  )

USE Accounts
GO

-- INSERT INTO Accounts VALUES(NEWID(), 1000.000)
-- GO

SELECT * FROM Accounts
    GO



CREATE OR ALTER PROC DebitAccount
@FromAccount UNIQUEIDENTIFIER,
@Amount DECIMAL
AS
BEGIN

    IF NOT EXISTS(SELECT TOP 1 1 FROM Accounts WHERE AccountId <> @FromAccount)
    BEGIN
        SELECT -1 AS AccountId
        RETURN
    END 


    IF NOT EXISTS(SELECT TOP 1 1 FROM Accounts WHERE AccountId = @FromAccount AND Balance < @Amount)
    BEGIN
     SELECT -2 AS AccountId
     RETURN
    END


    UPDATE Accounts SET
    Balance = Balance - (@Amount)
    WHERE AccountId = @FromAccount

    SELECT 1 AS AccountId

END
GO

SELECT * FROM Accounts
    GO

exec DebitAccount '8F4241A0-A61E-4804-82BF-5EF79A258484', 100







