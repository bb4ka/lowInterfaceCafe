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

namespace RazorPagesMovie.Pages_Administrators
{
    public class EditModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public EditModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Administrator Administrator { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var administrator =  await _context.Administrators.FirstOrDefaultAsync(m => m.AdminId == id);
            if (administrator == null)
            {
                return NotFound();
            }
            Administrator = administrator;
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

            if (!Regex.IsMatch(Administrator.PhoneNumber ?? string.Empty, @"^\d+$"))
            {
                ModelState.AddModelError(nameof(Administrator.PhoneNumber), "Телефон должен содержать только цифры.");
                return Page();
            }

            _context.Attach(Administrator).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdministratorExists(Administrator.AdminId))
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
                    if (pg.ConstraintName == "uq_admin_phone")
                    {
                        ModelState.AddModelError(nameof(Administrator.PhoneNumber), "Телефон уже используется другим администратором.");
                    }
                    else if (pg.ConstraintName == "uq_admin_email")
                    {
                        ModelState.AddModelError(nameof(Administrator.Email), "Email уже используется другим администратором.");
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

        private bool AdministratorExists(int id)
        {
            return _context.Administrators.Any(e => e.AdminId == id);
        }
    }
}
