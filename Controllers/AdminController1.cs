using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using BusSeatBooking.Data;
using BusSeatBooking.Models;
using System.Text.Json;

namespace BusSeatBooking.Controllers
{
    public class AdminController : Controller
    {
        private readonly BusBookingContext _context;

        public AdminController(BusBookingContext context) => _context = context;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin123")
                return RedirectToAction("Dashboard");
            ViewBag.Error = "Invalid username or password!";
            return View();
        }

        public IActionResult Dashboard()
        {
            var allBookings   = _context.Bookings.ToList();
            var allSchedules  = _context.BusSchedules.ToList();
            var today         = DateTime.Today;

            // ── KPI cards ──
            ViewBag.TotalBookings     = allBookings.Count;
            ViewBag.ActiveBookings    = allBookings.Count(b => b.Status == "Active");
            ViewBag.CancelledBookings = allBookings.Count(b => b.Status == "Cancelled");
            ViewBag.TotalRoutes       = allSchedules.Count;
            ViewBag.UpcomingCount     = allSchedules.Count(s => s.TravelDate >= today && s.TravelDate <= today.AddDays(7));

            // ── Recent bookings table ──
            ViewBag.RecentBookings = allBookings.OrderByDescending(b => b.Id).Take(8).ToList();

            // ── Upcoming schedules ──
            ViewBag.UpcomingSchedules = allSchedules.Where(s => s.TravelDate >= today).OrderBy(s => s.TravelDate).Take(6).ToList();

            // ── Chart 1: Bookings per day (last 7 days) ──
            var last7 = Enumerable.Range(0, 7).Select(i => today.AddDays(-6 + i)).ToList();
            var bookingsPerDay = last7.Select(d => new {
                label = d.ToString("MMM dd"),
                count = allBookings.Count(b => b.TravelDate.Date == d)
            }).ToList();
            ViewBag.ChartDayLabels = JsonSerializer.Serialize(bookingsPerDay.Select(x => x.label).ToList());
            ViewBag.ChartDayData   = JsonSerializer.Serialize(bookingsPerDay.Select(x => x.count).ToList());

            // ── Chart 2: Bookings per route (top 6) ──
            var byRoute = allBookings
                .GroupBy(b => b.Route)
                .OrderByDescending(g => g.Count())
                .Take(6)
                .Select(g => new { label = g.Key, count = g.Count() })
                .ToList();
            ViewBag.ChartRouteLabels = JsonSerializer.Serialize(byRoute.Select(x => x.label).ToList());
            ViewBag.ChartRouteData   = JsonSerializer.Serialize(byRoute.Select(x => x.count).ToList());

            // ── Chart 3: Active vs Cancelled (doughnut) ──
            ViewBag.ChartStatusData = JsonSerializer.Serialize(new[] {
                allBookings.Count(b => b.Status == "Active"),
                allBookings.Count(b => b.Status == "Cancelled")
            });

            // ── Chart 4: Bookings per bus layout ──
            var layoutBookings = allBookings
                .Join(allSchedules,
                    b => new { b.Route, Date = b.TravelDate.Date },
                    s => new { s.Route, Date = s.TravelDate.Date },
                    (b, s) => s.BusLayout)
                .GroupBy(l => l)
                .Select(g => new { label = g.Key, count = g.Count() })
                .ToList();
            ViewBag.ChartLayoutLabels = JsonSerializer.Serialize(layoutBookings.Select(x => x.label).ToList());
            ViewBag.ChartLayoutData   = JsonSerializer.Serialize(layoutBookings.Select(x => x.count).ToList());

            return View();
        }

        public IActionResult ViewBookings()
        {
            var bookings = _context.Bookings.OrderByDescending(b => b.Id).ToList();
            return View(bookings);
        }

        public IActionResult ManageRoutes()
        {
            var schedules = _context.BusSchedules.OrderBy(s => s.TravelDate).ThenBy(s => s.Route).ToList();
            return View(schedules);
        }

        public IActionResult BookingDetails(int id)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CancelBooking(int id)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking != null) { booking.Status = "Cancelled"; _context.SaveChanges(); }
            return RedirectToAction("ViewBookings");
        }

        [HttpGet]
        public IActionResult BookedSeats(string route, string date)
        {
            if (!DateTime.TryParse(date, out var travelDate))
                return Json(new { seats = new List<string>(), layout = "Standard2x2" });

            var seats = _context.Bookings
                .Where(b => b.Route == route && b.TravelDate.Date == travelDate.Date && b.Status == "Active")
                .Select(b => b.SeatNumber).ToList();

            var layout = _context.BusSchedules
                .Where(s => s.Route == route && s.TravelDate.Date == travelDate.Date)
                .Select(s => s.BusLayout).FirstOrDefault() ?? "Standard2x2";

            return Json(new { seats, layout });
        }

        [HttpGet]
        public IActionResult AddRoute() => View(new BusSchedule { TravelDate = DateTime.Today.AddDays(1) });

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AddRoute(BusSchedule schedule)
        {
            if (!ModelState.IsValid) return View(schedule);
            _context.BusSchedules.Add(schedule);
            _context.SaveChanges();
            TempData["Success"] = "Route added successfully.";
            return RedirectToAction("ManageRoutes");
        }

        [HttpGet]
        public IActionResult EditRoute(int id)
        {
            var schedule = _context.BusSchedules.FirstOrDefault(s => s.ScheduleId == id);
            if (schedule == null) return NotFound();
            return View(schedule);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditRoute(BusSchedule schedule)
        {
            if (!ModelState.IsValid) return View(schedule);
            _context.BusSchedules.Update(schedule);
            _context.SaveChanges();
            TempData["Success"] = "Route updated successfully.";
            return RedirectToAction("ManageRoutes");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteRoute(int id)
        {
            var schedule = _context.BusSchedules.FirstOrDefault(s => s.ScheduleId == id);
            if (schedule != null) { _context.BusSchedules.Remove(schedule); _context.SaveChanges(); }
            TempData["Success"] = "Route deleted.";
            return RedirectToAction("ManageRoutes");
        }

        public IActionResult Logout() => RedirectToAction("Login");
    }
}
