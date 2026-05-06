using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Waiters
{
    public class DeleteModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public DeleteModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Waiter Waiter { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var waiter = await _context.Waiters.FirstOrDefaultAsync(m => m.WaiterId == id);

            if (waiter is not null)
            {
                Waiter = waiter;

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

            var waiter = await _context.Waiters.FindAsync(id);
            if (waiter != null)
            {
                Waiter = waiter;
                _context.Waiters.Remove(Waiter);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
