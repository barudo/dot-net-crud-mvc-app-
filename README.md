# Pay Table CRUD MVC App

ASP.NET Core MVC starter application for loading pay table CSV data into SQL Server and performing CRUD operations without Entity Framework.

## Scope

This project implements the requested .NET MVC solution for the provided pay table CSV.

- Targets .NET 8.
- Uses ASP.NET Core MVC.
- Uses SQL Server.
- Does not use Entity Framework.
- Uses ADO.NET with stored procedures and typed SQL parameters.
- Includes separate model, controller, repository, and view files.
- Displays the SQL Server rows in an HTML table.
- Includes an AngularJS 1.8 `ng-repeat` example on the list page.

## Attachment Handling

The original file in `attachments/` was left untouched.

A working copy was created at:

```text
data/CurrentPTData.csv
```

The SQL import script is based on that copied file.

## Project Files

- `PayTableCrudMvcApp.csproj` - .NET 8 MVC project file.
- `Program.cs` - application startup and route configuration.
- `docker-compose.yml` - local SQL Server container for development.
- `Models/PayTable.cs` - model matching the CSV table entity.
- `Controllers/PayTablesController.cs` - MVC CRUD controller.
- `Repositories/IPayTableRepository.cs` - repository contract.
- `Repositories/PayTableRepository.cs` - ADO.NET SQL Server implementation.
- `Views/PayTables/` - list, create, edit, details, and delete views.
- `scripts/sql/setup-pay-table.sql` - SQL Server database, table, stored procedures, and CSV import script.
- `data/CurrentPTData.csv` - copied CSV used by the import script.

## CSV Columns

The copied CSV contains these columns:

```text
PAY_TABLE,START_DATE,END_DATE,PAY_PLAN,GRADE,STEP,BASIC_SALARY
```

The SQL table maps those columns to:

| CSV Column | SQL Column | Type |
| --- | --- | --- |
| `PAY_TABLE` | `PayTableCode` | `varchar(20)` |
| `START_DATE` | `StartDate` | `date` |
| `END_DATE` | `EndDate` | `date` |
| `PAY_PLAN` | `PayPlan` | `varchar(10)` |
| `GRADE` | `Grade` | `varchar(10)` |
| `STEP` | `Step` | `varchar(10)` |
| `BASIC_SALARY` | `BasicSalary` | `decimal(18,2)` |

The SQL table also adds `PayTableId` as the identity primary key.

## Database Setup

The project includes everything needed to create the SQL Server database and load the copied CSV file:

- CSV source: `data/CurrentPTData.csv`
- SQL setup/import script: `scripts/sql/setup-pay-table.sql`
- Database created by the script: `PayTableDb`
- Table loaded by the script: `dbo.PayTables`

The setup script is repeatable for local development. It creates the database if needed, recreates the stored procedures, truncates `dbo.PayTables`, and reloads the rows from the CSV file.

### Option A: Docker SQL Server

1. Start SQL Server:

   ```bash
   docker compose up -d
   ```

   On Apple Silicon Macs, the compose file uses `platform: linux/amd64` because the official SQL Server image is an AMD64 Linux container.

2. Wait until SQL Server is healthy:

   ```bash
   docker compose ps
   ```

3. Run the database setup and CSV loading script:

   ```bash
   docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd \
     -S localhost \
     -U sa \
     -P 'PayTablePass123!' \
     -C \
     -i /var/opt/mssql/scripts/setup-pay-table.sql
   ```

   If your SQL Server image has the older tool path, use:

   ```bash
   docker compose exec sqlserver /opt/mssql-tools/bin/sqlcmd \
     -S localhost \
     -U sa \
     -P 'PayTablePass123!' \
     -C \
     -i /var/opt/mssql/scripts/setup-pay-table.sql
   ```

4. Confirm the CSV rows were loaded:

   ```bash
   docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd \
     -S localhost \
     -U sa \
     -P 'PayTablePass123!' \
     -C \
     -d PayTableDb \
     -Q "SELECT COUNT(*) AS PayTableRows FROM dbo.PayTables;"
   ```

The compose file mounts:

- `data/CurrentPTData.csv` to `/var/opt/mssql/import/CurrentPTData.csv`
- `scripts/sql/setup-pay-table.sql` to `/var/opt/mssql/scripts/setup-pay-table.sql`

The SQL script reads the mounted CSV from:

```sql
DECLARE @CsvPath nvarchar(4000) = N'/var/opt/mssql/import/CurrentPTData.csv';
```

The app is already configured to connect to this Docker SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=PayTableDb;User Id=sa;Password=PayTablePass123!;TrustServerCertificate=True;"
  }
}
```

### Option B: Existing SQL Server

1. Make sure SQL Server can read the CSV file.

2. Open `scripts/sql/setup-pay-table.sql`.

3. Update this variable if needed:

   ```sql
   DECLARE @CsvPath nvarchar(4000) = N'/var/opt/mssql/import/CurrentPTData.csv';
   ```

4. Run the script against SQL Server.

   Example with `sqlcmd`:

   ```bash
   sqlcmd -S localhost -U sa -P '<password>' -i scripts/sql/setup-pay-table.sql
   ```

5. Confirm the data load:

   ```bash
   sqlcmd -S localhost -U sa -P '<password>' -d PayTableDb -Q "SELECT COUNT(*) AS PayTableRows FROM dbo.PayTables;"
   ```

The script creates:

- Database: `PayTableDb`
- Table: `dbo.PayTables`
- Stored procedures:
  - `dbo.PayTable_GetAll`
  - `dbo.PayTable_GetById`
  - `dbo.PayTable_Insert`
  - `dbo.PayTable_Update`
  - `dbo.PayTable_Delete`

## Application Setup

1. Install the .NET 8 SDK.

2. Confirm the SQL Server connection string in `appsettings.json`.

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost,1433;Database=PayTableDb;User Id=sa;Password=PayTablePass123!;TrustServerCertificate=True;"
     }
   }
   ```

   For SQL authentication, use a connection string like:

   ```text
   Server=localhost;Database=PayTableDb;User Id=sa;Password=<password>;TrustServerCertificate=True;
   ```

3. Start the SQL Server container if it is not already running:

   ```bash
   docker compose up -d
   ```

4. Load or refresh the database data:

   ```bash
   docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd \
     -S localhost \
     -U sa \
     -P 'PayTablePass123!' \
     -C \
     -i /var/opt/mssql/scripts/setup-pay-table.sql
   ```

5. Restore and build the app:

   ```bash
   dotnet restore
   dotnet build
   ```

6. Run the server on the local HTTP port:

   ```bash
   dotnet run --urls http://localhost:5041
   ```

7. Open the pay table page in a browser:

   ```text
   http://localhost:5041/PayTables
   ```

   The server stays running while the terminal command is active. Press `Ctrl+C` in that terminal to stop it.

The default route opens the pay table list page:

```text
/PayTables
```

## CRUD Behavior

The MVC app supports:

- List all pay table rows.
- View one pay table row.
- Create a pay table row.
- Edit a pay table row.
- Delete a pay table row.

All database calls go through `PayTableRepository` and execute stored procedures with typed parameters.

## AngularJS Example

The list view at `Views/PayTables/Index.cshtml` renders the same dataset twice:

- Once with normal Razor MVC table rendering.
- Once with AngularJS 1.8 using `ng-repeat`.

The AngularJS section receives the server-loaded SQL data as JSON from the MVC model.

## Feasibility Notes

This project is doable with the provided CSV. The CSV has the fields needed to create a SQL Server table and implement CRUD around that entity.

The local environment used to create this project did not have the `dotnet` SDK installed, so the files were created manually and could not be built or run locally in this workspace.
