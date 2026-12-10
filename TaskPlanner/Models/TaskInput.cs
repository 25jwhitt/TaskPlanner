using System.ComponentModel.DataAnnotations;

namespace TaskPlanner.Models;

public class TaskInput
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Due date")]
    [DataType(DataType.Date)]
    public DateOnly? DueDate { get; set; }

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; set; } = Priority.Normal;
}