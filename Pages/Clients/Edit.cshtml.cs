using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Clients
{
    public class EditModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public EditModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Client Client { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = await _context.Clients.FirstOrDefaultAsync(m => m.ClientId == id);
            if (client == null)
            {
                return NotFound();
            }
            Client = client;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!Regex.IsMatch(Client.PhoneNumber ?? string.Empty, @"^\d+$"))
            {
                ModelState.AddModelError(nameof(Client.PhoneNumber), "Телефон должен содержать только цифры.");
                return Page();
            }

            if (Client.RegistrationDate > DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(nameof(Client.RegistrationDate), "Дата регистрации не может быть в будущем.");
                return Page();
            }

            _context.Attach(Client).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientExists(Client.ClientId))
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
                if (ex.InnerException is PostgresException pg)
                {
                    if (pg.ConstraintName == "uq_client_phone")
                    {
                        ModelState.AddModelError(nameof(Client.PhoneNumber), "Телефон уже используется другим клиентом.");
                    }
                    else if (pg.ConstraintName == "uq_client_email")
                    {
                        ModelState.AddModelError(nameof(Client.Email), "Email уже используется другим клиентом.");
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
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private bool ClientExists(int id)
        {
            return _context.Clients.Any(e => e.ClientId == id);
        }
    }
}
