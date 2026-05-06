using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Bookings
{
    public class EditModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public EditModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Booking Booking { get; set; } = default!;

        private void PopulateSelectLists(Booking booking, bool includeClient = true)
        {
            if (includeClient)
            {
                ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId", booking.ClientId);
            }
            ViewData["TableId"] = new SelectList(_context.Tables, "TableId", "TableId", booking.TableId);
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking =  await _context.Bookings.FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null)
            {
                return NotFound();
            }
            Booking = booking;
            PopulateSelectLists(Booking, includeClient: User.IsInRole("Admin"));
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Booking.Client");
            ModelState.Remove("Booking.Table");
            ModelState.Remove("Booking.Orderdetails");

            if (User.IsInRole("Client"))
            {
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (!int.TryParse(clientIdClaim, out var clientId))
                {
                    ModelState.AddModelError(string.Empty, "Не удалось определить клиента.");
                }
                else
                {
                    Booking.ClientId = clientId;
                }
            }

            if (!ModelState.IsValid)
            {
                PopulateSelectLists(Booking, includeClient: User.IsInRole("Admin"));
                return Page();
            }

            _context.Attach(Booking).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(Booking.BookingId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                PopulateSelectLists(Booking, includeClient: User.IsInRole("Admin"));
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }
    }
}
