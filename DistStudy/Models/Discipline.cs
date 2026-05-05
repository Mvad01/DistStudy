using System.ComponentModel.DataAnnotations;

namespace DistStudy.Models
{
    public class Discipline
    {
        public int Id { get; set; }
        [MaxLength(3000)]
        public required string Title { get; set; }
    }
}
