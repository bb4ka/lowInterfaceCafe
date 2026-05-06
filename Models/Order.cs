using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RazorPagesMovie.Models;

public partial class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    public int ClientId { get; set; }

    [Required]
    public int WaiterId { get; set; }

    [Required]
    public int CookId { get; set; }

    [Required]
    public int TableId { get; set; }

    [Required]
    [StringLength(20)]
    public string OrderType { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    public DateOnly OrderDatetime { get; set; }

    [Precision(8, 2)]
    public decimal TotalPrice { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual Cook Cook { get; set; } = null!;

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual Table Table { get; set; } = null!;

    public virtual Waiter Waiter { get; set; } = null!;
}
