using Clinc_Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Clinc_Api.Contexts
{
    public class ClinicDbContext:DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Clinic> Clinics { get; set; } = default!;
        public DbSet<Doctor> Doctors { get; set; } = default!;
    }
}
