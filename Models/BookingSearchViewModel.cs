namespace BusSeatBooking.Models
{
    public class BookingSearchViewModel
    {
        public string? BookingId { get; set; }
        public string? PhoneNumber { get; set; }
        public Booking? Result { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
