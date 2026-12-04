CREATE TABLE [dbo].[Customers]
(
    [CustomerId]     INT           NOT NULL PRIMARY KEY
    , [CustomerName] NVARCHAR(100) NOT NULL
    , [Gender]       NVARCHAR(50)  NOT NULL
    , [Age]          INT           NOT NULL
    , [HomeAddress]  NVARCHAR(255) NOT NULL
    , [ZipCode]      NVARCHAR(20)  NOT NULL
    , [City]         NVARCHAR(100) NOT NULL
    , [State]        NVARCHAR(100) NOT NULL
    , [Country]      NVARCHAR(100) NOT NULL
);
