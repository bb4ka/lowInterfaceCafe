using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RazorPagesMovie.Models;

public partial class Waiter
{
    [Key]
    public int WaiterId { get; set; }

    [Required]
    [StringLength(70)]
    public string FullName { get; set; } = null!;

    [Required]
    [StringLength(15)]
    public string PhoneNumber { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
