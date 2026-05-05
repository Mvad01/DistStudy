using System.ComponentModel.DataAnnotations;

namespace DistStudy.Models
{
    public class TestTheme
    {
        public int Id { get; set; }

        [MaxLength(3000)]
        public required string Title { get; set; }
        public required Discipline Discipline { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}
