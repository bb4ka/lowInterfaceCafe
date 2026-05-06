using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RazorPagesMovie.Models;

public partial class Cook
{
    [Key]
    public int CookId { get; set; }

    [Required]
    [StringLength(70)]
    public string FullName { get; set; } = null!;

    [Required]
    [StringLength(15)]
    public string PhoneNumber { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
