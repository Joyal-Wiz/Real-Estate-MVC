using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Data;
using Microsoft.EntityFrameworkCore;

namespace Real_Estate.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Dashboard()
        {
            var users = await _context.Users.ToListAsync();
            var properties = await _context.PropertyListings.ToListAsync();
            var bookings = await _context.Bookings.ToListAsync();

            ViewBag.TotalUsers = users.Count;
            ViewBag.TotalProperties = properties.Count;
            ViewBag.ActiveListings = properties.Count(p => p.IsApproved);
            ViewBag.TotalBookings = bookings.Count;

            ViewBag.Flagged = properties.Count(p => p.IsFlagged);

            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> Properties()
        {
            var properties = await _context.PropertyListings.ToListAsync();
            return View(properties);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var property = await _context.PropertyListings.FindAsync(id);

            if (property != null)
            {
                property.IsApproved = !property.IsApproved;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Properties");
        }
        [HttpPost]
        public async Task<IActionResult> ToggleFlag(int id)
        {
            var property = await _context.PropertyListings.FindAsync(id);

            if (property != null)
            {
                property.IsFlagged = !property.IsFlagged;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Properties");
        }
    }
}