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
        public Dishcategory Dishcategory { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Dishcategories.Add(Dishcategory);
            try
            {
                await _context.SaveChangesAsync();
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
    }
}
