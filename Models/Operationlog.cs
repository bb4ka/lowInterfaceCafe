using System;
using System.Collections.Generic;

namespace RazorPagesMovie.Models;

public partial class Operationlog
{
    public int LogId { get; set; }

    public string OperationType { get; set; } = null!;

    public string TableName { get; set; } = null!;

    public int RecordId { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime? PerformedAt { get; set; }

    public string? PerformedBy { get; set; }
}
