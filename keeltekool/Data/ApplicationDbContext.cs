using keeltekool.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Keelekursus> Keelekursused { get; set; }
        public DbSet<Opetaja> Opetajad { get; set; }
        public DbSet<Koolitus> Koolitused { get; set; }
        public DbSet<Registreerimine> Registreerimised { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Takista kaskaad-kustutamist ringviidete korral
            builder.Entity<Registreerimine>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Opetaja>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
