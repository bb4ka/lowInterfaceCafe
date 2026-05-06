using System;
using System.Collections.Generic;

namespace RazorPagesMovie.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int DishId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal QuantityAvailable { get; set; }

    public decimal QuantityPerDish { get; set; }

    public virtual ICollection<Compositionofthedish> Compositionofthedishes { get; set; } = new List<Compositionofthedish>();

    public virtual Dish Dish { get; set; } = null!;
}
