using Microsoft.AspNetCore.Mvc;
using BusSeatBooking.Data;
using BusSeatBooking.Models;
using BusSeatBooking.Services;

namespace BusSeatBooking.Controllers
{
    public class HomeController : Controller
    {
        private readonly BusBookingContext _context;
        private readonly INotificationService _notifications;

        public HomeController(BusBookingContext context, INotificationService notifications)
        {
            _context = context;
            _notifications = notifications;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult BookTicket()
        {
            ViewBag.Schedules = _context.BusSchedules
                .OrderBy(s => s.Route)
                .ThenBy(s => s.TravelDate)
                .ToList();
            ViewBag.BookedSeats = new List<string>();
            ViewBag.BusLayout = "Standard2x2";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BookTicket(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Schedules = _context.BusSchedules.OrderBy(s => s.Route).ToList();
                ViewBag.BookedSeats = new List<string>();
                return View(booking);
            }

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            await _notifications.SendBookingConfirmationAsync(booking);

            return RedirectToAction("BookingConfirmed", new { id = booking.Id });
        }

        public IActionResult BookingConfirmed(int id)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return RedirectToAction("Index");
            return View(booking);
        }

        [HttpGet]
        public IActionResult SearchBooking() => View(new BookingSearchViewModel());

        [HttpPost]
        public IActionResult SearchBooking(BookingSearchViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.BookingId) && string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                model.ErrorMessage = "Please enter a Booking ID or Phone Number.";
                return View(model);
            }

            var query = _context.Bookings.AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.BookingId) && int.TryParse(model.BookingId, out int bid))
                query = query.Where(b => b.Id == bid);
            else if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
                query = query.Where(b => b.PhoneNumber == model.PhoneNumber);

            model.Result = query.FirstOrDefault();

            if (model.Result == null)
                model.ErrorMessage = "No booking found with the provided details.";

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id, string phoneNumber)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.Id == id && b.PhoneNumber == phoneNumber);
            if (booking == null) return RedirectToAction("SearchBooking");

            booking.Status = "Cancelled";
            _context.SaveChanges();

            await _notifications.SendCancellationNoticeAsync(booking);

            return RedirectToAction("BookingConfirmed", new { id = booking.Id });
        }
    }
}
