IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers])
    BEGIN
        BULK INSERT [dbo].[Customers]
        FROM '/import/customers.csv'
        WITH
        (
            FORMAT = 'CSV'
            , FIRSTROW = 2
            , FIELDTERMINATOR = ','
            , ROWTERMINATOR = '0x0d0a'
            , TABLOCK
        );
    END;

IF NOT EXISTS (SELECT 1 FROM [dbo].[Products])
    BEGIN
        BULK INSERT [dbo].[Products]
        FROM '/import/products.csv'
        WITH
        (
            FORMAT = 'CSV'
            , FIRSTROW = 2
            , FIELDTERMINATOR = ','
            , ROWTERMINATOR = '0x0d0a'
            , TABLOCK
        );
    END;

IF NOT EXISTS (SELECT 1 FROM [dbo].[Orders])
    BEGIN
        BULK INSERT [dbo].[Orders]
        FROM '/import/orders.csv'
        WITH
        (
            FORMAT = 'CSV'
            , FIRSTROW = 2
            , FIELDTERMINATOR = ','
            , ROWTERMINATOR = '0x0d0a'
            , TABLOCK
        );
    END;

IF NOT EXISTS (SELECT 1 FROM [dbo].[Sales])
    BEGIN
        CREATE TABLE #SalesStaging
        (
            [SalesId]        INT            NOT NULL
            , [OrderId]      INT            NOT NULL
            , [ProductId]    INT            NOT NULL
            , [PricePerUnit] DECIMAL(18, 2) NOT NULL
            , [Quantity]     INT            NOT NULL
            , [TotalPrice]   DECIMAL(18, 2) NOT NULL
        );

        BULK INSERT #SalesStaging
        FROM '/import/sales.csv'
        WITH
        (
            FORMAT = 'CSV'
            , FIRSTROW = 2
            , FIELDTERMINATOR = ','
            , ROWTERMINATOR = '0x0d0a'
            , TABLOCK
        );

        INSERT INTO [dbo].[Sales]
        (
            [OrderId]
            , [ProductId]
            , [PricePerUnit]
            , [Quantity]
            , [TotalPrice]
        )
        SELECT
            [OrderId]
            , [ProductId]
            , [PricePerUnit]
            , [Quantity]
            , [TotalPrice]
        FROM #SalesStaging;

        DROP TABLE #SalesStaging;
    END;
