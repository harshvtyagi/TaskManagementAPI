using System.ComponentModel.DataAnnotations;
using TaskManagement.Api.Models.Enums;

namespace TaskManagement.Api.DTOs.Task
{
    public class UpdateTaskStatusDto
    {
        [Required]
        public TaskState Status { get; set; }
    }
}
