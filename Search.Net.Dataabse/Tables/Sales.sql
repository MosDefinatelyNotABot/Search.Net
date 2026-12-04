CREATE TABLE [dbo].[Sales]
(
    [OrderId]        INT            NOT NULL
    , [ProductId]    INT            NOT NULL
    , [PricePerUnit] DECIMAL(18, 2) NOT NULL
    , [Quantity]     INT            NOT NULL
    , [TotalPrice]   DECIMAL(18, 2) NOT NULL
    , CONSTRAINT [FK_Sales_Orders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([OrderId])
    , CONSTRAINT [FK_Sales_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId])
);
