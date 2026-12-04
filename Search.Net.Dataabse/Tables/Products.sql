CREATE TABLE [dbo].[Products]
(
    [ProductId]     INT            NOT NULL PRIMARY KEY
    , [ProductType] NVARCHAR(50)   NOT NULL
    , [ProductName] NVARCHAR(100)  NOT NULL
    , [Size]        NVARCHAR(20)   NOT NULL
    , [Colour]      NVARCHAR(50)   NOT NULL
    , [Price]       DECIMAL(18, 2) NOT NULL
    , [Quantity]    INT            NOT NULL
    , [Description] NVARCHAR(500)  NOT NULL
);
