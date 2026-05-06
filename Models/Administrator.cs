using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RazorPagesMovie.Models;

public partial class Administrator
{
    [Key]
    public int AdminId { get; set; }

    [Required]
    [StringLength(70)]
    public string FullName { get; set; } = null!;

    [Required]
    [StringLength(15)]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    [StringLength(50)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
