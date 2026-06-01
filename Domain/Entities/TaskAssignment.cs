using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class TaskAssignment
{
    public int Id { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "TaskId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "TaskId must be a positive number")]
    public int TaskId { get; set; }

    [Required(ErrorMessage = "UserId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive number")]
    public int UserId { get; set; }

    public Task Task { get; set; } = null!;  
    public User User { get; set; } = null!;
}