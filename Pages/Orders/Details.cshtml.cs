using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages.Orders
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public DetailsModel(StreetcafeContext context)
        {
            _context = context;
        }

        public Order Order { get; set; } = default!;
        public List<Orderdetail> OrderDetails { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Cook)
                .Include(o => o.Waiter)
                .Include(o => o.Table)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (Order == null)
                return NotFound();

            if (User.IsInRole("Client"))
            {
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (int.TryParse(clientIdClaim, out int clientId) && Order.ClientId != clientId)
                {
                    return Forbid();
                }
            }

            OrderDetails = await _context.Orderdetails
                .Include(od => od.Dish)
                .Where(od => od.OrderId == id)
                .ToListAsync();

            return Page();
        }
    }
}