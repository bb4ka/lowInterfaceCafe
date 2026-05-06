using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RazorPagesMovie.Models;

public partial class Dishcategory
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(20)]
    public string CategoryName { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Type { get; set; } = null!;

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
