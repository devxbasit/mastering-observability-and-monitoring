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
        SELECT -1 AS AccountId, 999 as Balance
        RETURN;
    END 


    IF EXISTS(SELECT TOP 1 1 FROM Accounts WHERE AccountId = @AccountId AND Balance < @Amount)
    BEGIN
     SELECT -2 AS AccountId
     RETURN;
    END

    IF (@Amount <= 0)
    BEGIN
        SELECT -3 as AccountId
        RETURN;
    END


    UPDATE Accounts SET
    Balance = Balance - (@Amount)
    WHERE AccountId = @AccountId

    SELECT 1 AS AccountId, 100 AS Balance

END
GO




SELECT * FROM Accounts

-- SELECT NEWID()


-- DELETE FROM Accounts
-- INSERT INTO Accounts VALUES('9A62CB8F-7879-425B-AC05-8DF981D31564', 1000000.000)
-- GO

-- UPDATE Accounts SET Balance = 2000


exec DebitAccount @AccountId='9A62CB8F-7879-425B-AC05-8DF981D31564',@Amount=100.094514








