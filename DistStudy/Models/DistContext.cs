using DistStudy.Models;
using Microsoft.EntityFrameworkCore;

namespace DistStudy.Models
{
    public class DistContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Answer> Answers { get; set; } = null!;
        public DbSet<Attempt> Attempts { get; set; } = null!;
        public DbSet<Discipline> Disciplines { get; set; } = null!;
        public DbSet<Question> Questions { get; set; } = null!;
        public DbSet<TestTheme> TestThemes { get; set; } = null!;
        public DistContext(DbContextOptions<DistContext> options)
            : base(options)
        {
            Database.EnsureCreated();   // создаем базу данных при первом обращении
        }
    }
}

