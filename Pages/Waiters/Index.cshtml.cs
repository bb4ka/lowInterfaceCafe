using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using Microsoft.AspNetCore.Authorization;
namespace RazorPagesMovie.Pages_Waiters
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public IndexModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        public IList<Waiter> Waiter { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Waiter = await _context.Waiters.ToListAsync();
        }
    }
}
