using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineBookingMahesh.Data;
using OnlineBookingMahesh.Models.Entites;

namespace OnlineBookingMahesh.Controllers
{
    public class BookingsController : Controller
    {
        private readonly MaheshDbContext _context;
        private readonly HttpClient _httpClient;

        public BookingsController(MaheshDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient("PmsApiClient");

        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            return View(await _context.Bookings.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(m => m.Booking_Num == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Booking_Num,GuestName,CheckInDate,CheckOutDate,Amount,Subscribe")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                booking.Booking_Num = Guid.NewGuid();
                _context.Add(booking);
                await _context.SaveChangesAsync();
                // Save to Web API
                var response = await _httpClient.PostAsJsonAsync("api/bookings", booking);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Content("API Error: " + error);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Booking_Num,GuestName,CheckInDate,CheckOutDate,Amount,Subscribe")] Booking booking)
        {
            if (id != booking.Booking_Num) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();

                    // Update in PMS API
                    var response = await _httpClient.PutAsJsonAsync($"api/bookings/{id}", booking);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        return Content("API Error: " + error);
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    //if (!BookingExists(booking.Id)) return NotFound();
                    //else throw;
                    if (BookingExists(booking.Booking_Num)) throw;
                    else return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }


        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(m => m.Booking_Num == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(Guid id)
        {
            return _context.Bookings.Any(e => e.Booking_Num == id);
        }
    }
}
