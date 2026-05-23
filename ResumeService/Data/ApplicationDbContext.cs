using Microsoft.EntityFrameworkCore;
using ResumeService.Models;

namespace ResumeService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
       DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }

        public DbSet<Resume> Resumes => Set<Resume>();
    }
}
