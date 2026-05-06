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
    public class CreateModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public CreateModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Client Client { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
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

            _context.Clients.Add(Client);
            try
            {
                await _context.SaveChangesAsync();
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
    }
}
