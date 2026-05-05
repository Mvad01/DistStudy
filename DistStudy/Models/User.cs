namespace DistStudy.Models
{
    public class User
    {
        public int Id { get; set; }

        public required string Login { get; set; }

        public required string Pass { get; set; }

        public required string Role { get; set; }
        public virtual ICollection<TestTheme> TestThemes { get; set; }
    }
}
