using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Task
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MinLength(3, ErrorMessage = "Title must be at least 3 characters")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [MinLength(10, ErrorMessage = "Description must be at least 10 characters")]
    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Due date is required")]
    [DataType(DataType.DateTime)]
    public DateTime DueDate { get; set; }

    [Required(ErrorMessage = "ProjectId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "ProjectId must be a positive number")]
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "UserId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive number")]
    public int UserId { get; set; }

    public Project Project { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
}