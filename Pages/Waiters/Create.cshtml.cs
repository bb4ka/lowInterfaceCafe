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

namespace RazorPagesMovie.Pages_Waiters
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
        public Waiter Waiter { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!Regex.IsMatch(Waiter.PhoneNumber ?? string.Empty, @"^\d+$"))
            {
                ModelState.AddModelError(nameof(Waiter.PhoneNumber), "Телефон должен содержать только цифры.");
                return Page();
            }

            _context.Waiters.Add(Waiter);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is PostgresException pg && pg.ConstraintName == "uq_waiter_phone")
                {
                    ModelState.AddModelError(nameof(Waiter.PhoneNumber), "Телефон уже используется другим официантом.");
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
