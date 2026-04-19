using System.ComponentModel.DataAnnotations;

namespace TodoGit.Models
{
    public class Todo
    {
        public int Id { get; set; }

        [Required]
        public string TaskName { get; set; }

        public bool IsCompleted { get; set; }
    }
}