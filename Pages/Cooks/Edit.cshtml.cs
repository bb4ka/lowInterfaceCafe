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
    public class EditModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public EditModel(StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Cook Cook { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cook =  await _context.Cooks.FirstOrDefaultAsync(m => m.CookId == id);
            if (cook == null)
            {
                return NotFound();
            }
            Cook = cook;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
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

            _context.Attach(Cook).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CookExists(Cook.CookId))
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

        private bool CookExists(int id)
        {
            return _context.Cooks.Any(e => e.CookId == id);
        }
    }
}
