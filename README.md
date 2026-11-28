# FlightBoard

A small ASP.NET Core (Razor Pages) app that lists flights, shows details in a modal, and lets you add and delete flights. Data is stored in SQL Server and accessed with ADO.NET and stored procedures (no Entity Framework or other ORM). All flight data is made up.

## Pages

- **Flight Board (`/`)**: table of flights loaded from the database. Clicking a row opens a modal with that flight's details, fetched from the API with JavaScript. The modal has a **Delete flight** button.
- **Add Flight (`/AddFlight`)**: form that creates a flight by POSTing JSON to the API. Validation errors from the API are shown on the page.

## API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/flights/{id}` | Get one flight |
| POST | `/api/flights` | Create a flight (returns 201, or 400 if invalid) |
| DELETE | `/api/flights/{id}` | Delete a flight (returns 204, or 404 if not found) |

## Tech

.NET 10, ASP.NET Core Razor Pages, API controller, vanilla JavaScript (`fetch`), Bootstrap, SQL Server with `Microsoft.Data.SqlClient`.

## Database

`Database/schema.sql` creates the `FlightBoard` database, the `Flights` table, 10 sample rows, and four stored procedures: `GetFlights`, `GetFlightById`, `InsertFlight`, `DeleteFlight`. Re-running the script resets the data.

## Running it

1. Install the .NET 10 SDK and SQL Server Express or LocalDB.
2. Run `Database/schema.sql` against your SQL Server instance.
3. Check the connection string in `appsettings.json` (`ConnectionStrings:FlightBoard`). It defaults to `(localdb)\MSSQLLocalDB`, so change `Server` if you use another instance.
4. Run `dotnet run` from the project folder (or press F5 in Visual Studio) and open the https URL it prints.