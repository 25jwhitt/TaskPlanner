using System.ComponentModel.DataAnnotations;

namespace TaskPlanner.Models;

public enum Priority
{
    Low,
    Normal,
    High
}

public class PlannerTask
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateOnly? DueDate { get; set; }

    public Priority Priority { get; set; } = Priority.Normal;

    public bool IsCompleted { get; set; }
}