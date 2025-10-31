using Banksystem.Models;
using Microsoft.EntityFrameworkCore;

namespace Banksystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<account> accounts { get; set; }
        public DbSet<bankcard> bankcards { get; set; }
        public DbSet<branch> branchs { get; set; }

        public DbSet<customer> customers { get; set; }
    }
}
