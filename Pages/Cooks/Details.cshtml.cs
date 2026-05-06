using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Cooks
{
    public class DetailsModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public DetailsModel(StreetcafeContext context)
        {
            _context = context;
        }

        public Cook Cook { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cook = await _context.Cooks.FirstOrDefaultAsync(m => m.CookId == id);

            if (cook is not null)
            {
                Cook = cook;

                return Page();
            }

            return NotFound();
        }
    }
}
