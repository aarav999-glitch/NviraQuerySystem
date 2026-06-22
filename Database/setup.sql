USE NaviraAI;
GO

--------------------------------------------------
-- TABLES
--------------------------------------------------

IF OBJECT_ID('ClientPnL', 'U') IS NULL
BEGIN
    CREATE TABLE ClientPnL
    (
        ClientCode VARCHAR(20),
        PnL DECIMAL(18,2)
    );
END
GO

IF OBJECT_ID('ClientPosition', 'U') IS NULL
BEGIN
    CREATE TABLE ClientPosition
    (
        ClientCode VARCHAR(20),
        ProductName VARCHAR(100),
        Quantity INT
    );
END
GO

IF OBJECT_ID('LedgerBalance', 'U') IS NULL
BEGIN
    CREATE TABLE LedgerBalance
    (
        ClientCode VARCHAR(20),
        CurrencyCode VARCHAR(10),
        Balance DECIMAL(18,2)
    );
END
GO

IF OBJECT_ID('MarginStatus', 'U') IS NULL
BEGIN
    CREATE TABLE MarginStatus
    (
        ClientCode VARCHAR(20),
        Status VARCHAR(50)
    );
END
GO

IF OBJECT_ID('TradeActivity', 'U') IS NULL
BEGIN
    CREATE TABLE TradeActivity
    (
        ClientCode VARCHAR(20),
        TradeCount INT,
        TradeDate DATE
    );
END
GO

--------------------------------------------------
-- CLEAR SAMPLE DATA
--------------------------------------------------

DELETE FROM ClientPnL;
DELETE FROM ClientPosition;
DELETE FROM LedgerBalance;
DELETE FROM MarginStatus;
DELETE FROM TradeActivity;
GO

--------------------------------------------------
-- SAMPLE DATA
--------------------------------------------------

INSERT INTO ClientPnL
VALUES
('CC456',45000.50),
('AB123',12000.75),
('CC789',-5000.00);
GO

INSERT INTO ClientPosition
VALUES
('CC123','Gold Futures',50),
('CC456','NIFTY Futures',25),
('AB123','BankNifty Options',10);
GO

INSERT INTO LedgerBalance
VALUES
('CC123','USD',250000.00),
('CC456','INR',150000.00),
('AB123','INR',75000.00);
GO

INSERT INTO MarginStatus
VALUES
('CC789','Settled'),
('CC456','Margin Available'),
('AB123','Margin Warning');
GO

INSERT INTO TradeActivity
VALUES
('CC456',25,'2026-06-12'),
('AB123',12,'2026-06-15'),
('CC789',8,'2026-06-18');
GO

--------------------------------------------------
-- VIEWS
--------------------------------------------------

IF OBJECT_ID('vClientPnL', 'V') IS NOT NULL
    DROP VIEW vClientPnL;
GO

CREATE VIEW vClientPnL AS
SELECT * FROM ClientPnL;
GO

IF OBJECT_ID('vClientPosition', 'V') IS NOT NULL
    DROP VIEW vClientPosition;
GO

CREATE VIEW vClientPosition AS
SELECT * FROM ClientPosition;
GO

IF OBJECT_ID('vLedgerBalance', 'V') IS NOT NULL
    DROP VIEW vLedgerBalance;
GO

CREATE VIEW vLedgerBalance AS
SELECT * FROM LedgerBalance;
GO

IF OBJECT_ID('vMarginStatus', 'V') IS NOT NULL
    DROP VIEW vMarginStatus;
GO

CREATE VIEW vMarginStatus AS
SELECT * FROM MarginStatus;
GO

IF OBJECT_ID('vTradeActivity', 'V') IS NOT NULL
    DROP VIEW vTradeActivity;
GO

CREATE VIEW vTradeActivity AS
SELECT * FROM TradeActivity;
GO

--------------------------------------------------
-- STORED PROCEDURES
--------------------------------------------------

IF OBJECT_ID('usp_AI_GetClientPnL', 'P') IS NOT NULL
    DROP PROCEDURE usp_AI_GetClientPnL;
GO

CREATE PROCEDURE usp_AI_GetClientPnL
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vClientPnL
    WHERE ClientCode = @ClientCode;
END
GO

IF OBJECT_ID('usp_AI_GetClientPosition', 'P') IS NOT NULL
    DROP PROCEDURE usp_AI_GetClientPosition;
GO

CREATE PROCEDURE usp_AI_GetClientPosition
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vClientPosition
    WHERE ClientCode = @ClientCode;
END
GO

IF OBJECT_ID('usp_AI_GetLedgerBalance', 'P') IS NOT NULL
    DROP PROCEDURE usp_AI_GetLedgerBalance;
GO

CREATE PROCEDURE usp_AI_GetLedgerBalance
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vLedgerBalance
    WHERE ClientCode = @ClientCode;
END
GO

IF OBJECT_ID('usp_AI_GetMarginStatus', 'P') IS NOT NULL
    DROP PROCEDURE usp_AI_GetMarginStatus;
GO

CREATE PROCEDURE usp_AI_GetMarginStatus
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vMarginStatus
    WHERE ClientCode = @ClientCode;
END
GO

IF OBJECT_ID('usp_AI_GetTradeCount', 'P') IS NOT NULL
    DROP PROCEDURE usp_AI_GetTradeCount;
GO

CREATE PROCEDURE usp_AI_GetTradeCount
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vTradeActivity
    WHERE ClientCode = @ClientCode;
END
GO