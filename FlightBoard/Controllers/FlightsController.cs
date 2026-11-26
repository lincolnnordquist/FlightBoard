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

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Flight>> GetById(int id) //sends either a flight or an http result (like 404 not found)
    {
        var flight = await _flights.GetFlightByIdAsync(id);

        if (flight is null)
        {
            return NotFound();
        }

        return Ok(flight);
    }
}