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

CREATE OR ALTER PROC DebitAccount
@AccountId UNIQUEIDENTIFIER,
@Amount DECIMAL
AS
BEGIN

    IF NOT EXISTS(SELECT TOP 1 1 FROM Accounts WHERE AccountId = @AccountId)
    BEGIN
        SELECT -1 AS AccountId
        RETURN
    END 


    IF EXISTS(SELECT TOP 1 1 FROM Accounts WHERE AccountId = @AccountId AND Balance < @Amount)
    BEGIN
     SELECT -2 AS AccountId
     RETURN
    END


    UPDATE Accounts SET
    Balance = Balance - (@Amount)
    WHERE AccountId = @AccountId

    SELECT 1 AS AccountId

END
GO

exec DebitAccount '7671119C-96C2-4372-801E-B39CEF2E15FD', 100


-- SELECT * FROM Accounts
-- UPDATE Accounts SET Balance = 2000




