/*
    SQL Server setup script for the Pay Table CRUD MVC app.

    Before running:
    1. Update @CsvPath below to a path SQL Server can read.
    2. If SQL Server runs in Docker, copy data/CurrentPTData.csv into the container first.
       Example:
       docker cp data/CurrentPTData.csv <container_name>:/var/opt/mssql/import/CurrentPTData.csv
       Then set @CsvPath = N'/var/opt/mssql/import/CurrentPTData.csv'
*/

IF DB_ID(N'PayTableDb') IS NULL
BEGIN
    CREATE DATABASE PayTableDb;
END;
GO

USE PayTableDb;
GO

IF OBJECT_ID(N'dbo.PayTable_Delete', N'P') IS NOT NULL DROP PROCEDURE dbo.PayTable_Delete;
IF OBJECT_ID(N'dbo.PayTable_Update', N'P') IS NOT NULL DROP PROCEDURE dbo.PayTable_Update;
IF OBJECT_ID(N'dbo.PayTable_Insert', N'P') IS NOT NULL DROP PROCEDURE dbo.PayTable_Insert;
IF OBJECT_ID(N'dbo.PayTable_GetById', N'P') IS NOT NULL DROP PROCEDURE dbo.PayTable_GetById;
IF OBJECT_ID(N'dbo.PayTable_GetAll', N'P') IS NOT NULL DROP PROCEDURE dbo.PayTable_GetAll;
GO

IF OBJECT_ID(N'dbo.PayTables', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PayTables
    (
        PayTableId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PayTables PRIMARY KEY,
        PayTableCode varchar(20) NOT NULL,
        StartDate date NOT NULL,
        EndDate date NOT NULL,
        PayPlan varchar(10) NOT NULL,
        Grade varchar(10) NOT NULL,
        [Step] varchar(10) NOT NULL,
        BasicSalary decimal(18,2) NOT NULL,
        CreatedAtUtc datetime2(0) NOT NULL CONSTRAINT DF_PayTables_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc datetime2(0) NULL
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.PayTable_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PayTableId,
        PayTableCode,
        StartDate,
        EndDate,
        PayPlan,
        Grade,
        [Step],
        BasicSalary
    FROM dbo.PayTables
    ORDER BY PayTableCode, PayPlan, Grade, [Step], StartDate;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PayTable_GetById
    @PayTableId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PayTableId,
        PayTableCode,
        StartDate,
        EndDate,
        PayPlan,
        Grade,
        [Step],
        BasicSalary
    FROM dbo.PayTables
    WHERE PayTableId = @PayTableId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PayTable_Insert
    @PayTableCode varchar(20),
    @StartDate date,
    @EndDate date,
    @PayPlan varchar(10),
    @Grade varchar(10),
    @Step varchar(10),
    @BasicSalary decimal(18,2),
    @PayTableId int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.PayTables
    (
        PayTableCode,
        StartDate,
        EndDate,
        PayPlan,
        Grade,
        [Step],
        BasicSalary
    )
    VALUES
    (
        @PayTableCode,
        @StartDate,
        @EndDate,
        @PayPlan,
        @Grade,
        @Step,
        @BasicSalary
    );

    SET @PayTableId = CONVERT(int, SCOPE_IDENTITY());
END;
GO

CREATE OR ALTER PROCEDURE dbo.PayTable_Update
    @PayTableId int,
    @PayTableCode varchar(20),
    @StartDate date,
    @EndDate date,
    @PayPlan varchar(10),
    @Grade varchar(10),
    @Step varchar(10),
    @BasicSalary decimal(18,2),
    @RowsAffected int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PayTables
    SET
        PayTableCode = @PayTableCode,
        StartDate = @StartDate,
        EndDate = @EndDate,
        PayPlan = @PayPlan,
        Grade = @Grade,
        [Step] = @Step,
        BasicSalary = @BasicSalary,
        UpdatedAtUtc = SYSUTCDATETIME()
    WHERE PayTableId = @PayTableId;

    SET @RowsAffected = @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PayTable_Delete
    @PayTableId int,
    @RowsAffected int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.PayTables
    WHERE PayTableId = @PayTableId;

    SET @RowsAffected = @@ROWCOUNT;
END;
GO

DECLARE @CsvPath nvarchar(4000) = N'/var/opt/mssql/import/CurrentPTData.csv';

CREATE TABLE #PayTableCsv
(
    PAY_TABLE varchar(20) NULL,
    START_DATE varchar(30) NULL,
    END_DATE varchar(30) NULL,
    PAY_PLAN varchar(10) NULL,
    GRADE varchar(10) NULL,
    [STEP] varchar(10) NULL,
    BASIC_SALARY varchar(40) NULL
);

DECLARE @BulkInsertSql nvarchar(max) =
    N'BULK INSERT #PayTableCsv
      FROM ''' + REPLACE(@CsvPath, '''', '''''') + N'''
      WITH
      (
          FIRSTROW = 2,
          FIELDTERMINATOR = '','',
          ROWTERMINATOR = ''0x0a'',
          TABLOCK
      );';

EXEC sys.sp_executesql @BulkInsertSql;

TRUNCATE TABLE dbo.PayTables;

INSERT INTO dbo.PayTables
(
    PayTableCode,
    StartDate,
    EndDate,
    PayPlan,
    Grade,
    [Step],
    BasicSalary
)
SELECT
    LTRIM(RTRIM(PAY_TABLE)),
    TRY_CONVERT(date, START_DATE, 23),
    TRY_CONVERT(date, END_DATE, 23),
    LTRIM(RTRIM(PAY_PLAN)),
    LTRIM(RTRIM(GRADE)),
    LTRIM(RTRIM([STEP])),
    TRY_CONVERT(decimal(18,2), REPLACE(BASIC_SALARY, CHAR(13), ''))
FROM #PayTableCsv
WHERE
    TRY_CONVERT(date, START_DATE, 23) IS NOT NULL
    AND TRY_CONVERT(date, END_DATE, 23) IS NOT NULL
    AND TRY_CONVERT(decimal(18,2), REPLACE(BASIC_SALARY, CHAR(13), '')) IS NOT NULL;

SELECT COUNT(*) AS ImportedRows
FROM dbo.PayTables;
GO
