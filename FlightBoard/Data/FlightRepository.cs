using System.Data;
using FlightBoard.Models;
using Microsoft.Data.SqlClient;

namespace FlightBoard.Data;

public class FlightRepository
{
    private readonly string _connectionString;

    public FlightRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("FlightBoard")
        // connectionString comes from appsettings.json
            ?? throw new InvalidOperationException("Connection string 'FlightBoard' was not found.");
    }

    public async Task<List<Flight>> GetFlightsAsync()
    {
        var flights = new List<Flight>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.GetFlights", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            //loops through each row
        {
            flights.Add(new Flight 
            // GetOrdinal finds the column's position, and GetString pulls the value from the position
            {
                FlightId = reader.GetInt32(reader.GetOrdinal("FlightId")),
                FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
                Origin = reader.GetString(reader.GetOrdinal("Origin")),
                Destination = reader.GetString(reader.GetOrdinal("Destination")),
                DepartureTime = reader.GetDateTime(reader.GetOrdinal("DepartureTime")),
                Status = reader.GetString(reader.GetOrdinal("Status"))
            });
        }

        return flights;
    }

    public async Task<Flight?> GetFlightByIdAsync(int flightId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.GetFlightById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(new SqlParameter("@FlightId", SqlDbType.Int) { Value = flightId });
        // prevents injection

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        int gateOrdinal = reader.GetOrdinal("Gate");
        int aircraftOrdinal = reader.GetOrdinal("Aircraft");

        return new Flight
        {
            FlightId = reader.GetInt32(reader.GetOrdinal("FlightId")),
            FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
            Origin = reader.GetString(reader.GetOrdinal("Origin")),
            Destination = reader.GetString(reader.GetOrdinal("Destination")),
            DepartureTime = reader.GetDateTime(reader.GetOrdinal("DepartureTime")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            Gate = reader.IsDBNull(gateOrdinal) ? null : reader.GetString(gateOrdinal),
            Aircraft = reader.IsDBNull(aircraftOrdinal) ? null : reader.GetString(aircraftOrdinal)
        };
    }

    public async Task<int> CreateFlightAsync(Flight flight)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.InsertFlight", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@FlightNumber", SqlDbType.NVarChar, 10) { Value = flight.FlightNumber });
        command.Parameters.Add(new SqlParameter("@Origin", SqlDbType.NChar, 3) { Value = flight.Origin });
        command.Parameters.Add(new SqlParameter("@Destination", SqlDbType.NChar, 3) { Value = flight.Destination });
        command.Parameters.Add(new SqlParameter("@DepartureTime", SqlDbType.DateTime2) { Value = flight.DepartureTime });
        command.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = flight.Status });
        command.Parameters.Add(new SqlParameter("@Gate", SqlDbType.NVarChar, 5) { Value = (object?)flight.Gate ?? DBNull.Value });
        command.Parameters.Add(new SqlParameter("@Aircraft", SqlDbType.NVarChar, 30) { Value = (object?)flight.Aircraft ?? DBNull.Value });

        await connection.OpenAsync();
        var newId = await command.ExecuteScalarAsync();
        return Convert.ToInt32(newId);
    }

    public async Task<bool> DeleteFlightAsync(int flightId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.DeleteFlight", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(new SqlParameter("@FlightId", SqlDbType.Int) { Value = flightId });

        await connection.OpenAsync();
        var rowsDeleted = await command.ExecuteScalarAsync();
        // ExecuteScalarAsync returns the first column of the first row
        return Convert.ToInt32(rowsDeleted) > 0;
    }
}

