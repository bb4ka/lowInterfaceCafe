using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_DishCategories
{
    public class EditModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public EditModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Dishcategory Dishcategory { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dishcategory =  await _context.Dishcategories.FirstOrDefaultAsync(m => m.CategoryId == id);
            if (dishcategory == null)
            {
                return NotFound();
            }
            Dishcategory = dishcategory;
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

            _context.Attach(Dishcategory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DishcategoryExists(Dishcategory.CategoryId))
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
                if (ex.InnerException is PostgresException pg && pg.ConstraintName == "uq_category_name")
                {
                    ModelState.AddModelError(nameof(Dishcategory.CategoryName), "Такая категория уже существует.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private bool DishcategoryExists(int id)
        {
            return _context.Dishcategories.Any(e => e.CategoryId == id);
        }
    }
}
