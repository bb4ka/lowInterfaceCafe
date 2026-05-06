using System;
using System.Collections.Generic;

namespace RazorPagesMovie.Models;

public partial class Compositionofthedish
{
    public int CompositionOfTheDishId { get; set; }

    public short Quantity { get; set; }

    public string UnitOfMeasurement { get; set; } = null!;

    public int ProductId { get; set; }

    public int OrderDetailId { get; set; }

    public virtual Orderdetail OrderDetail { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
