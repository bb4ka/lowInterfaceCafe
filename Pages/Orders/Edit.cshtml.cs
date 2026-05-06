using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Orders
{
    public class EditModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public EditModel(StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            Order = order;
            PopulateSelectLists(Order);
            return Page();
        }

        private void PopulateSelectLists(Order order)
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "Name", order.ClientId);
            ViewData["CookId"] = new SelectList(_context.Cooks, "CookId", "FullName", order.CookId);

            ViewData["TableId"] = new SelectList(_context.Tables.Select(t => new
            {
                t.TableId,
                Display = $"Стол №{t.TableId} ({t.Seats} мест)"
            }), "TableId", "Display", order.TableId);

            ViewData["WaiterId"] = new SelectList(_context.Waiters, "WaiterId", "FullName", order.WaiterId);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Order.Client");
            ModelState.Remove("Order.Cook");
            ModelState.Remove("Order.Table");
            ModelState.Remove("Order.Waiter");
            ModelState.Remove("Order.Orderdetails");

            if (!ModelState.IsValid)
            {
                PopulateSelectLists(Order);
                return Page();
            }

            _context.Attach(Order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(Order.OrderId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}