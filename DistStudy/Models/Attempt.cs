namespace DistStudy.Models
{
    public class Attempt
    {
        public int Id { get; set; }
        public required User Student { get; set; }
        public int Mark { get; set; }
        public required TestTheme TestTheme { get; set; }
        public DateTime TestDate { get; set; }
    }
}
