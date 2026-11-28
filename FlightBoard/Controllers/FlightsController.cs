using FlightBoard.Data;
using FlightBoard.Models;
using Microsoft.AspNetCore.Mvc;

namespace FlightBoard.Controllers;

[ApiController] // turns on http behavior
[Route("api/[controller]")] //sets the url (removes controller from name): /api/flights
public class FlightsController : ControllerBase // controllerbase is the base class for api controllers, it gives helpers like Ok() and NotFound()
{

    [HttpGet("ping")]
    public IActionResult Ping() => Ok("pong");


    private readonly FlightRepository _flights;

    public FlightsController(FlightRepository flights)
    {
        _flights = flights;
    }

    [HttpGet("{id:int}")] // get a single flight by id
    public async Task<ActionResult<Flight>> GetById(int id) //sends either a flight or an http result (like 404 not found)
    {
        var flight = await _flights.GetFlightByIdAsync(id);

        if (flight is null)
        {
            return NotFound();
        }

        return Ok(flight);
    }

    [HttpPost] // post a single flight
    public async Task<ActionResult<Flight>> Create(CreateFlightRequest request)
    {
        var flight = new Flight
        {
            FlightNumber = request.FlightNumber.Trim().ToUpperInvariant(),
            Origin = request.Origin.Trim().ToUpperInvariant(),
            Destination = request.Destination.Trim().ToUpperInvariant(),
            DepartureTime = request.DepartureTime!.Value,
            Status = request.Status,
            Gate = string.IsNullOrWhiteSpace(request.Gate) ? null : request.Gate.Trim().ToUpperInvariant(),
            Aircraft = string.IsNullOrWhiteSpace(request.Aircraft) ? null : request.Aircraft.Trim()
        };

        flight.FlightId = await _flights.CreateFlightAsync(flight);

        return CreatedAtAction(nameof(GetById), new { id = flight.FlightId }, flight);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _flights.DeleteFlightAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}