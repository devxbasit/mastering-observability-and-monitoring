-- CREATE DATABASE Accounts
-- GO



-- USE Accounts
-- GO



-- CREATE TABLE Accounts (
--     AccountId UNIQUEIDENTIFIER NOT NULL,
--     Balance DECIMAL(19, 4) NOT NULL
-- )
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


 exec DebitAccount '4FB22FD8-5042-4C35-8A97-6B6239BCF8CB', 100


SELECT * FROM Accounts


-- DELETE FROM Accounts
-- INSERT INTO Accounts VALUES(NEWID(), 1000000.000)
-- INSERT INTO Accounts VALUES(NEWID(), 5000000.000)
-- GO


-- UPDATE Accounts SET Balance = 2000

