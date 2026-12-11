using System.ComponentModel.DataAnnotations;
using HotelReservation.Core.DTOs;

namespace HotelReservation.FrontOffice.Models;

public sealed class SearchRoomsViewModel
{
    [Required, DataType(DataType.Date)] public DateTime Arrival { get; set; } = DateTime.Today;
    [Required, DataType(DataType.Date)] public DateTime Departure { get; set; } = DateTime.Today.AddDays(1);
    public IReadOnlyList<ClientRoomDto> Rooms { get; set; } = [];
}

public sealed class BookingViewModel
{
    [Required] public int IdChambre { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Arrival { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Departure { get; set; }
    [Range(1, 20)] public int People { get; set; } = 1;
    public ClientRoomDto? Room { get; set; }
}

public sealed class EditBookingViewModel
{
    [Required] public int IdReservation { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Arrival { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Departure { get; set; }
}
