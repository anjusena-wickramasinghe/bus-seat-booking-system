using System;
using System.ComponentModel.DataAnnotations;

namespace BusSeatBooking.Models
{
    public class BusSchedule
    {
        [Key]
        public int ScheduleId { get; set; }

        [Required]
        public string Route { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime TravelDate { get; set; }

        [Required]
        public string AvailableSeats { get; set; } = null!; // e.g., "1A,1B,1C,1D,2A..."

        // Standard2x2 | Luxury2x1 | Minibus2x1 | Sleeper1x1
        public string BusLayout { get; set; } = "Standard2x2";
    }
}
