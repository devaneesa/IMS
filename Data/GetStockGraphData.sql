IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetStockGraphData')
    DROP PROCEDURE GetStockGraphData;
GO

CREATE PROCEDURE GetStockGraphData
AS
BEGIN
    SELECT 
        CAST(TransactionDate AS DATE) AS TransactionDate,
        SUM(CASE WHEN TransactionType = 'IN' THEN Quantity ELSE 0 END) AS TotalStockIn,
        SUM(CASE WHEN TransactionType = 'OUT' THEN Quantity ELSE 0 END) AS TotalStockOut
    FROM StockTransactions
    GROUP BY CAST(TransactionDate AS DATE)
    ORDER BY TransactionDate;
END
GO
