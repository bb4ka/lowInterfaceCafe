using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages.Orders
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public IndexModel(StreetcafeContext context)
        {
            _context = context;
        }

        public IList<Order> Orders { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (User.IsInRole("Admin"))
            {
                Orders = await _context.Orders
                    .Include(o => o.Client)
                    .Include(o => o.Cook)
                    .Include(o => o.Waiter)
                    .Include(o => o.Table)
                    .ToListAsync();
            }
            else if (User.IsInRole("Client"))
            {
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (int.TryParse(clientIdClaim, out int clientId))
                {
                    Orders = await _context.Orders
                        .Include(o => o.Client)
                        .Include(o => o.Cook)
                        .Include(o => o.Waiter)
                        .Include(o => o.Table)
                        .Where(o => o.ClientId == clientId)
                        .ToListAsync();
                }
            }
        }
    }
}