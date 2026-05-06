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
    public class DetailsModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public DetailsModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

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
    }
}
