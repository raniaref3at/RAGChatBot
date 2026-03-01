using Microsoft.Extensions.Primitives;
using System.ComponentModel.DataAnnotations;

namespace RAGChatBot.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = null!;
        [StringLength(200)]
        public string Description { get; set; } = null!;
        [Range(100, 10000)]
        public int Price { get; set; }
    }
}
