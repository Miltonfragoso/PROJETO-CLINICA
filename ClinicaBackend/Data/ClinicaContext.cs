using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Models;
namespace ClinicaBackend.Data 
{ 
    public class ClinicaContext : DbContext 
    { 
        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options) {} 
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Triagem> Triagens { get; set; }
        public DbSet<Atendimento> Atendimentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Paciente>()
                .HasMany(p => p.Triagens)
                .WithOne(t => t.Paciente)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Paciente>()
                .HasMany(p => p.Atendimentos)
                .WithOne(a => a.Paciente)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }

}