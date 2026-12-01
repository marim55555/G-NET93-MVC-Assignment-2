using Microsoft.EntityFrameworkCore;
using System.Reflection;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Contexts
{
    public class GymDBcontext : DbContext
    {
        public GymDBcontext(DbContextOptions options):base(options)
        {
                    
        }  
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Membership> Memberships { get; set; }


        
    }
}
