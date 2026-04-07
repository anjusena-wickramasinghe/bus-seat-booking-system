using System.ComponentModel.DataAnnotations;

namespace BusSeatBooking.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string Route { get; set; } = string.Empty;

        [Required]
        public DateTime TravelDate { get; set; }

        [Required]
        public string SeatNumber { get; set; } = string.Empty;

        [Required]
        public string PassengerName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public string Status { get; set; } = "Active";
    }
}
