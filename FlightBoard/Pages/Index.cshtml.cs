using FlightBoard.Data;
using FlightBoard.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightBoard.Pages;

public class IndexModel : PageModel
{
    private readonly FlightRepository _flights;

    public IndexModel(FlightRepository flights)
    {
        _flights = flights;
    }

    public List<Flight> Flights { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Flights = await _flights.GetFlightsAsync();
    }
}