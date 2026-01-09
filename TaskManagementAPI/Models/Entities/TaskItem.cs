using System.ComponentModel.DataAnnotations;
using TaskManagement.Api.Models.Enums;

namespace TaskManagement.Api.Models.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public TaskState Status { get; set; } = TaskState.TODO;

        [Required]
        public TaskPriority Priority { get; set; } = TaskPriority.MEDIUM;

        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public int? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }
    }
}
