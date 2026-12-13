using System.ComponentModel.DataAnnotations;

namespace TaskManagementApi.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public List<TaskItem> Tasks { get; set; } = new();
    }
}
