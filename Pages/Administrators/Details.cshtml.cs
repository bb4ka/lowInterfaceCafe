using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Administrators
{
    public class DetailsModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public DetailsModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        public Administrator Administrator { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var administrator = await _context.Administrators.FirstOrDefaultAsync(m => m.AdminId == id);

            if (administrator is not null)
            {
                Administrator = administrator;

                return Page();
            }

            return NotFound();
        }
    }
}
