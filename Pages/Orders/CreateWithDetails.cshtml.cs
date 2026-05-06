using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages.Orders
{
    [Authorize] 
    public class CreateWithDetailsModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public CreateWithDetailsModel(StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = new Order();

        [BindProperty]
        public List<int> DishIds { get; set; } = new List<int>();

        [BindProperty]
        public List<int> Quantities { get; set; } = new List<int>();

        [BindProperty]
        public List<string> Comments { get; set; } = new List<string>();

        public IActionResult OnGet()
        {
            LoadDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            
            Order.OrderDatetime = DateOnly.FromDateTime(DateTime.Today);
            Order.TotalPrice = 0; 

            if (User.IsInRole("Client"))
            {
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (int.TryParse(clientIdClaim, out int clientId))
                {
                    Order.ClientId = clientId;
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Не удалось определить ID клиента");
                    LoadDropdowns();
                    return Page();
                }


                var firstWaiter = await _context.Waiters.FirstOrDefaultAsync();
                var firstCook = await _context.Cooks.FirstOrDefaultAsync();

                if (firstWaiter == null || firstCook == null)
                {
                    ModelState.AddModelError(string.Empty, "В системе нет доступных официантов или поваров");
                    LoadDropdowns();
                    return Page();
                }

                Order.WaiterId = firstWaiter.WaiterId;
                Order.CookId = firstCook.CookId;
                Order.Status = "в ожидании"; 
            }

            if (DishIds == null || DishIds.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Выберите хотя бы одно блюдо");
                LoadDropdowns();
                return Page();
            }

            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();

            for (int i = 0; i < DishIds.Count; i++)
            {
                var orderDetail = new Orderdetail
                {
                    OrderId = Order.OrderId,
                    DishId = DishIds[i],
                    Quantity = Quantities[i],
                    Comment = Comments[i] ?? ""
                };
                _context.Orderdetails.Add(orderDetail);
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadDropdowns()
        {
    
            if (User.IsInRole("Admin"))
            {
                ViewData["Clients"] = new SelectList(_context.Clients, "ClientId", "Name");
                ViewData["Waiters"] = new SelectList(_context.Waiters, "WaiterId", "FullName");
                ViewData["Cooks"] = new SelectList(_context.Cooks, "CookId", "FullName");
            }

 
            ViewData["Tables"] = new SelectList(_context.Tables.Select(t => new
            {
                t.TableId,
                Display = $"Стол №{t.TableId} ({t.Seats} мест, {t.Type})"
            }), "TableId", "Display");

    
            ViewData["Dishes"] = new SelectList(
                _context.Dishes.Where(d => d.IsAvailable).Select(d => new
                {
                    d.DishId,
                    Display = $"{d.DishName} - {d.Price} руб."
                }),
                "DishId",
                "Display"
            );
        }
    }
}