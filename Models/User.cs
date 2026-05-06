using System;
using System.Collections.Generic;

namespace RazorPagesMovie.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public int? ClientId { get; set; }

    public int? AdminId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Administrator? Admin { get; set; }

    public virtual Client? Client { get; set; }
}
