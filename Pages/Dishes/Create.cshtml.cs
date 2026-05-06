using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RazorPagesMovie.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RazorPagesMovie.Pages_Dishes
{
    public class CreateModel : PageModel
    {
        private readonly RazorPagesMovie.Models.StreetcafeContext _context;

        public CreateModel(RazorPagesMovie.Models.StreetcafeContext context)
        {
            _context = context;
        }

        private void PopulateSelectLists(Dish? dish = null)
        {
            ViewData["CategoryId"] = new SelectList(_context.Dishcategories, "CategoryId", "CategoryId", dish?.CategoryId);
        }

        public IActionResult OnGet()
        {
            PopulateSelectLists();
            return Page();
        }

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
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

            _context.Dishes.Add(Dish);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is PostgresException pg)
                {
                    if (pg.ConstraintName == "uq_dish_name")
                    {
                        ModelState.AddModelError(nameof(Dish.DishName), "Ѕлюдо с таким названием уже существует.");
                    }
                    else if (pg.ConstraintName == "uq_dish_something_else") 
                    {
                        ModelState.AddModelError(string.Empty, "Ќарушено уникальное ограничение.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, pg.MessageText);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }

                PopulateSelectLists(Dish);
                return Page(); 
            }

            return RedirectToPage("./Index");
        }
    }
}
