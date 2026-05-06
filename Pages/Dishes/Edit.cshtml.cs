using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Pages_Dishes
{
    public class EditModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public EditModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        private void PopulateSelectLists(Dish dish)
        {
            ViewData["CategoryId"] = new SelectList(_context.Dishcategories, "CategoryId", "CategoryId", dish.CategoryId);
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dish =  await _context.Dishes.FirstOrDefaultAsync(m => m.DishId == id);
            if (dish == null)
            {
                return NotFound();
            }
            Dish = dish;
            PopulateSelectLists(Dish);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Dish.Category");
            ModelState.Remove("Dish.Orderdetails");
            ModelState.Remove("Dish.Products");

            if (!ModelState.IsValid)
            {
                PopulateSelectLists(Dish);
                return Page();
            }

            _context.Attach(Dish).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DishExists(Dish.DishId))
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

        private bool DishExists(int id)
        {
            return _context.Dishes.Any(e => e.DishId == id);
        }
    }
}
