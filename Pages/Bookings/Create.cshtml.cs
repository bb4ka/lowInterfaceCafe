using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RazorPagesMovie.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RazorPagesMovie.Pages_Bookings
{
    public class CreateModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public CreateModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        private void PopulateSelectLists(Booking? booking = null, bool includeClient = true)
        {
            if (includeClient)
            {
                ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId", booking?.ClientId);
            }
            ViewData["TableId"] = new SelectList(_context.Tables, "TableId", "TableId", booking?.TableId);
        }

        public IActionResult OnGet()
        {
            var booking = new Booking();

            if (User.IsInRole("Client"))
            {
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (int.TryParse(clientIdClaim, out var clientId))
                {
                    booking.ClientId = clientId;
                }
            }

            PopulateSelectLists(booking, includeClient: User.IsInRole("Admin"));
            return Page();
        }

        [BindProperty]
        public Booking Booking { get; set; } = default!;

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

            if (string.IsNullOrWhiteSpace(Booking.Status))
            {
                Booking.Status = "активна";
            }

            _context.Bookings.Add(Booking);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is PostgresException pg)
                {
                    if (pg.ConstraintName == "chk_booking_datetime")
                    {
                        ModelState.AddModelError(nameof(Booking.BookingDatetime), "Нельзя выбирать дату в прошлом.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, pg.MessageText);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }

                PopulateSelectLists(Booking, includeClient: User.IsInRole("Admin"));
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
