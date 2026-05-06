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

namespace RazorPagesMovie.Pages_Cooks
{
    public class CreateModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public CreateModel(StreetcafeContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Cook Cook { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!Regex.IsMatch(Cook.PhoneNumber ?? string.Empty, @"^\d+$"))
            {
                ModelState.AddModelError(nameof(Cook.PhoneNumber), "Телефон должен содержать только цифры.");
                return Page();
            }

            _context.Cooks.Add(Cook);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is PostgresException pg && pg.ConstraintName == "uq_cook_phone")
                {
                    ModelState.AddModelError(nameof(Cook.PhoneNumber), "Телефон уже используется другим поваром.");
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
