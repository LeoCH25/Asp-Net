using System.ComponentModel.DataAnnotations;

namespace Asp_Net.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        [Required]
        public string Priority { get; set; } = "Media";

        public bool IsCompleted { get; set; }

        public string? UserId { get; set; }
    }
}