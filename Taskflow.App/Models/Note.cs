using System;

namespace Taskflow.App.Models;

/// <summary>A free-form note stored in the notebook.</summary>
public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Category { get; set; }
    public string? Tags { get; set; }

    /// <summary>Marks the note as a favourite for quick access.</summary>
    public bool IsFavorite { get; set; }

    /// <summary>Pins the note to the top of the list.</summary>
    public bool IsPinned { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
