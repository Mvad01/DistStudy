using System.ComponentModel.DataAnnotations;

namespace DistStudy.Models
{
    public class Answer
    {
        public int Id { get; set; }
        [MaxLength(3000)]
        public required string AText { get; set; }
        public required Question Question { get; set; }
        public bool Status { get; set; }
    }
}