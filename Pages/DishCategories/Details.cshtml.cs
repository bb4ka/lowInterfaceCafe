using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_DishCategories
{
    public class DetailsModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public DetailsModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        public Dishcategory Dishcategory { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dishcategory = await _context.Dishcategories.FirstOrDefaultAsync(m => m.CategoryId == id);

            if (dishcategory is not null)
            {
                Dishcategory = dishcategory;

                return Page();
            }

            return NotFound();
        }
    }
}
