using System.ComponentModel.DataAnnotations;

namespace FlightBoard.Models;

public class CreateFlightRequest
{
    [Required, StringLength(10)]
    public string FlightNumber { get; set; } = string.Empty;

    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Origin must be a 3-letter airport code.")]
    public string Origin { get; set; } = string.Empty;

    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Destination must be a 3-letter airport code.")]
    public string Destination { get; set; } = string.Empty;

    [Required]
    public DateTime? DepartureTime { get; set; }

    [Required, AllowedValues("On Time", "Boarding", "Delayed", "Departed", "Cancelled")]
    public string Status { get; set; } = string.Empty;

    [StringLength(5)]
    public string? Gate { get; set; }

    [StringLength(30)]
    public string? Aircraft { get; set; }
}