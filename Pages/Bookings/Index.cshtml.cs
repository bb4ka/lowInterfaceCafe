using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Bookings
{
    public class IndexModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public IndexModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        public IList<Booking> Booking { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Booking = await _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Table).ToListAsync();
        }
    }
}
