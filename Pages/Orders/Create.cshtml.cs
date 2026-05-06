using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Orders
{
    public class CreateModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public CreateModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        private void PopulateSelectLists(Order? order = null)
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "ClientId", order?.ClientId);
            ViewData["CookId"] = new SelectList(_context.Cooks, "CookId", "CookId", order?.CookId);
            ViewData["TableId"] = new SelectList(_context.Tables, "TableId", "TableId", order?.TableId);
            ViewData["WaiterId"] = new SelectList(_context.Waiters, "WaiterId", "WaiterId", order?.WaiterId);
        }

        public IActionResult OnGet()
        {
            PopulateSelectLists();
            return Page();
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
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

            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
