# Supermarket Management Backend

Backend project for the supermarket management coursework. The API follows the task sheet target: ASP.NET Web API 2, .NET Framework 4.8, SQL Server and ADO.NET (`System.Data.SqlClient`). The implementation stays with the C#, classes, WinForms-oriented data binding and parameterized SQL patterns introduced in the course.

## Contents

- `src/Supermarket.Api`: REST API project with Swagger, SQL Server access, JWT authentication and role-based authorization.
- `database/01_schema.sql`: SQL Server DDL, based on the supplied ERD and extended for the task-sheet purchase, customer, promotion and return workflows.
- `database/02_seed.sql`: roles, units, initial categories and singleton settings.
- `docs/Backend-Guide.md`: database setup, API testing, frontend connection steps and assignment progress review.
- `tools/GeneratePasswordHash.ps1`: secure PBKDF2 password-hash generator for the first admin account.

## Setup

1. Open `SupermarketManagement.sln` in Visual Studio 2022+ and restore NuGet packages.
2. Run `database/01_schema.sql`, then `database/02_seed.sql` against an empty SQL Server database named `SupermarketManagement` (or update the connection string first).
3. Update `src/Supermarket.Api/Web.config` connection string and `JwtSecret` with a private random secret of at least 32 bytes. Do not commit real credentials.
4. Build and run the API with IIS Express. Swagger is at `/swagger`.
5. Run `tools/GeneratePasswordHash.ps1`, paste the generated hash into `SQLQuery1.sql`, then run that SQL file to create the first administrator. No default password is shipped.

## API map

- `POST /api/auth/login`, `/refresh`, `/logout`
- `GET/POST/PUT/DELETE /api/categories`
- `GET /api/users`, `POST /api/users`, `PUT /api/users/{id}/status`, `PUT /api/users/{id}/password` (admin managed)
- `GET/POST/PUT/DELETE /api/products` (search by name/SKU/barcode, pagination)
- `GET/POST/PUT /api/suppliers`
- `GET /api/inventory`, `POST /api/inventory/adjustments`, `GET /api/inventory/low-stock`
- `GET/POST /api/purchase-orders`, `POST /api/purchase-orders/{id}/receive`
- `GET/POST/PUT /api/customers`, `GET /api/customers/{id}/loyalty`, `GET/POST /api/promotions`, `PUT /api/promotions/{id}/status`
- `POST /api/sales/checkout` (promotion + points earn/redeem), `GET /api/sales`, `GET /api/sales/{id}`, `GET /api/sales/{id}/invoice`, `POST /api/sales/{id}/void`, `POST /api/sales/{id}/returns`
- `GET /api/reports/revenue`, `/inventory`, `/sales-by-cashier`
- `GET /api/dashboard`: cards, seven-day sales overview, category distribution, top products and low-stock list matching the existing Dashboard form.
- `GET /api/health`, `GET /api/roles`, `GET /api/brands`, `GET /api/units`, plus notification list/read endpoints.

All write queries use SQL parameters. Checkout, receipt and void operations use SQL transactions with inventory row locks and a movement ledger. Deletes on operational master data are soft deletes.

## ERD reconciliation

The supplied ERD uses PostgreSQL-style enum/type/comment/identity syntax mixed with SQL Server types. The schema script expresses the same core entities as executable SQL Server T-SQL: `IDENTITY`, `CHECK` constraints, `BIT`, `DATETIME2`, `NVARCHAR`, and `rowversion`. It also fixes the Employee/UserAccount foreign-key direction. The task sheet additionally requires goods receiving, customers, promotions, loyalty and returns, so those entities are added without removing the ERD's sales, stock movement, notification, settings and audit concepts. Role seeds use the four actors in the task sheet (Admin, Manager, Cashier, Stockkeeper); the legacy ERD's two-role note is therefore superseded for this project.

## Notes

- The checked-in frontend is a .NET Framework WinForms application, while the assignment sheet describes a React client. This backend exposes REST endpoints as requested by the sheet; the WinForms project currently has no API/SQL calls in `Dashboard.cs`, so integration still requires frontend wiring.
- Crystal Reports is not added because no report layout is supplied; report endpoints return data for the course's reporting/UI layer.
- `PCCV .NET.xlsx` is a plan, not an API acceptance contract. Endpoints cover listed backend work, but tax and return policy should be agreed by the team before production use. The starter loyalty rule is configurable in `StoreSetting`: earn 1 point per 10,000 VND after promotion discount and redeem each point for 1,000 VND; partial returns do not currently reverse points.
