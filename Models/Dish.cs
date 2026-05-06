using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RazorPagesMovie.Models;

public partial class Dish
{
    [Key]
    public int DishId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(30)]
    public string DishName { get; set; } = null!;

    [Required]
    public string Description { get; set; } = null!;

    [Required]
    public string Composition { get; set; } = null!;

    public bool IsAvailable { get; set; }

    [Precision(8, 2)]
    public decimal Price { get; set; }

    public virtual Dishcategory Category { get; set; } = null!;

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
