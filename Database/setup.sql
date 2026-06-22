USE NaviraAI;
GO

--------------------------------------------------
-- ClientPnL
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

INSERT INTO ClientPnL
VALUES
('CC456',45000.50),
('AB123',12000.75),
('CC789',-5000.00);
GO

--------------------------------------------------
-- ClientPosition
--------------------------------------------------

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

INSERT INTO ClientPosition
VALUES
('CC123','Gold Futures',50),
('CC456','NIFTY Futures',25),
('AB123','BankNifty Options',10);
GO

--------------------------------------------------
-- LedgerBalance
--------------------------------------------------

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

INSERT INTO LedgerBalance
VALUES
('CC123','USD',250000.00),
('CC456','INR',150000.00),
('AB123','INR',75000.00);
GO

--------------------------------------------------
-- MarginStatus
--------------------------------------------------

IF OBJECT_ID('MarginStatus', 'U') IS NULL
BEGIN
    CREATE TABLE MarginStatus
    (
        ClientCode VARCHAR(20),
        Status VARCHAR(50)
    );
END
GO

INSERT INTO MarginStatus
VALUES
('CC789','Settled'),
('CC456','Margin Available'),
('AB123','Margin Warning');
GO

--------------------------------------------------
-- TradeActivity
--------------------------------------------------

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

INSERT INTO TradeActivity
VALUES
('CC456',25,'2026-06-12'),
('AB123',12,'2026-06-15'),
('CC789',8,'2026-06-18');
GO
--------------------------------------------------
-- Views
--------------------------------------------------

CREATE VIEW vClientPnL AS
SELECT * FROM ClientPnL;
GO

CREATE VIEW vClientPosition AS
SELECT * FROM ClientPosition;
GO

CREATE VIEW vLedgerBalance AS
SELECT * FROM LedgerBalance;
GO

CREATE VIEW vMarginStatus AS
SELECT * FROM MarginStatus;
GO

CREATE VIEW vTradeActivity AS
SELECT * FROM TradeActivity;
GO
--------------------------------------------------
-- Stored Procedures
--------------------------------------------------

CREATE PROCEDURE usp_AI_GetClientPnL
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vClientPnL
    WHERE ClientCode = @ClientCode;
END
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

CREATE PROCEDURE usp_AI_GetLedgerBalance
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vLedgerBalance
    WHERE ClientCode = @ClientCode;
END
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

CREATE PROCEDURE usp_AI_GetTradeCount
    @ClientCode VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM vTradeActivity
    WHERE ClientCode = @ClientCode;
END
GO