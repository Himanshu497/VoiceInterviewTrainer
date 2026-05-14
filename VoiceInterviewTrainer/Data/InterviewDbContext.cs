using Microsoft.EntityFrameworkCore;
using VoiceInterviewTrainer.Models;

namespace VoiceInterviewTrainer.Data
{
    public class InterviewDbContext : DbContext
    {
        public DbSet<InterviewQuestion> Questions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost\SQLEXPRESS;Database=InterviewTrainerDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}