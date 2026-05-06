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
    public class DeleteModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public DeleteModel(StreetcafeContext context)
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

            var cook = await _context.Cooks.FirstOrDefaultAsync(m => m.CookId == id);

            if (cook is not null)
            {
                Cook = cook;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cook = await _context.Cooks.FindAsync(id);
            if (cook != null)
            {
                Cook = cook;
                _context.Cooks.Remove(Cook);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
