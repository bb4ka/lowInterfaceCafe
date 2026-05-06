using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RazorPagesMovie.Models;

public partial class Booking
{
    [Key]
    public int BookingId { get; set; }

    [Required]
    public int ClientId { get; set; }

    [Required]
    public int TableId { get; set; }

    [Required]
    [StringLength(100)]
    public string Preferences { get; set; } = null!;

    [Required]
    public DateOnly BookingDatetime { get; set; }

    [Required]
    public TimeOnly BookingTime { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual Table Table { get; set; } = null!;
}
