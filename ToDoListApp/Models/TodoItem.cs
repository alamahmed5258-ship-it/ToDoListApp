using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = "";

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime Deadline { get; set; }

        [MaxLength(200)]
        public string? FilePath { get; set; }
    }
}
