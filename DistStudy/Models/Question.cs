using System.ComponentModel.DataAnnotations;

namespace DistStudy.Models
{
    public class Question
    {
        public int Id { get; set; }
        [MaxLength(3000)]
        public required string QText { get; set; }
        public required TestTheme TestTheme { get; set; }
    }
}