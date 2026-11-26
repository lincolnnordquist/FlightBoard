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
}