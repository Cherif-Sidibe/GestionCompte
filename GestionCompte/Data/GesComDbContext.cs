using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GesComDbContext : DbContext
    {


        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Compte>()
                .ToTable("Comptes");
            modelBuilder.Entity<Compte>()
                .HasKey(c => c.Id);
            modelBuilder.Entity<Compte>()
                .Property(c => c.NomComplet)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<Compte>()
                .Property(c => c.NumeroCompte)
                .IsRequired();

            modelBuilder.Entity<Transaction>()
                .ToTable("Transactions");
            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.Id);

            modelBuilder.Entity<Compte>()
                .HasMany(c => c.Transactions)
                .WithOne(t => t.Compte)
                .HasForeignKey(t => t.CompteId);



        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=localhost;Port=3306;Database=gestioncompte;User=root;Password=241205;", new MySqlServerVersion(new Version(9, 4, 0)));
        }
    }

}