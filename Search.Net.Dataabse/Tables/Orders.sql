CREATE TABLE [dbo].[Orders]
(
    [OrderId]        INT            NOT NULL PRIMARY KEY
    , [CustomerId]   INT            NOT NULL
    , [Payment]      DECIMAL(18, 2) NOT NULL
    , [OrderDate]    DATE           NOT NULL
    , [DeliveryDate] DATE           NOT NULL
    , CONSTRAINT [FK_Orders_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId])
);
