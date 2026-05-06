using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using Microsoft.AspNetCore.Authorization;
namespace RazorPagesMovie.Pages_Administrators
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public IndexModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        public IList<Administrator> Administrator { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Administrator = await _context.Administrators.ToListAsync();
        }
    }
}
