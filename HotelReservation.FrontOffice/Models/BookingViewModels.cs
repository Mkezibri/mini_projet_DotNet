using System.ComponentModel.DataAnnotations;
using HotelReservation.Core.DTOs;

namespace HotelReservation.FrontOffice.Models;

public sealed class BookingViewModel
{
    [Required] public int IdChambre { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Arrival { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Departure { get; set; }
    [Range(1, 20)] public int People { get; set; } = 1;
    public ClientRoomDto? Room { get; set; }
    public decimal TotalPrice { get; set; }
    public int Nights { get; set; }
    public bool IsAvailable { get; set; }
}

public sealed class RoomDetailsViewModel
{
    public ClientRoomDto Room { get; set; } = new();
    [Required, DataType(DataType.Date)] public DateTime Arrival { get; set; } = DateTime.Today.AddDays(1);
    [Required, DataType(DataType.Date)] public DateTime Departure { get; set; } = DateTime.Today.AddDays(2);
    [Range(1, 20)] public int People { get; set; } = 1;
    public bool AvailabilityChecked { get; set; }
    public bool IsAvailable { get; set; }
    public decimal TotalPrice { get; set; }
    public int Nights { get; set; }
    public string? AvailabilityMessage { get; set; }
}

public sealed class EditBookingViewModel
{
    [Required] public int IdReservation { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Arrival { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Departure { get; set; }
    [Range(1, 20)] public int People { get; set; } = 1;
    public string RoomSummary { get; set; } = "";
    public decimal PrixParNuit { get; set; }
}
