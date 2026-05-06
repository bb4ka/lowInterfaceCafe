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
    public class IndexModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public IndexModel(StreetcafeContext context)
        {
            _context = context;
        }

        public IList<Cook> Cook { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Cook = await _context.Cooks.ToListAsync();
        }
    }
}
