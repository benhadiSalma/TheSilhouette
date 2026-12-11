using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Models;

namespace TheSilhouette.Data
{
    // Beheert de databanktabellen en hun onderlinge relaties.
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<ClothingItem> ClothingItems { get; set; }
        public DbSet<Outfit> Outfits { get; set; }
        public DbSet<OutfitItem> OutfitItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Behoudt de standaardconfiguratie van Identity.
            base.OnModelCreating(builder);

            // Samengestelde primaire sleutel voor de koppeltabel.
            builder.Entity<OutfitItem>()
                .HasKey(oi => new
                {
                    oi.OutfitId,
                    oi.ClothingItemId
                });

            // Een categorie bevat meerdere kledingstukken.
            builder.Entity<ClothingItem>()
                .HasOne(c => c.Category)
                .WithMany(c => c.ClothingItems)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Een gebruiker bezit meerdere kledingstukken.
            builder.Entity<ClothingItem>()
                .HasOne(c => c.User)
                .WithMany(u => u.ClothingItems)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Een gebruiker bezit meerdere outfits.
            builder.Entity<Outfit>()
                .HasOne(o => o.User)
                .WithMany(u => u.Outfits)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bij het verwijderen van een outfit worden
            // de bijbehorende koppelingen ook verwijderd.
            builder.Entity<OutfitItem>()
                .HasOne(oi => oi.Outfit)
                .WithMany(o => o.OutfitItems)
                .HasForeignKey(oi => oi.OutfitId)
                .OnDelete(DeleteBehavior.Cascade);

            // Een kledingstuk kan in meerdere outfits voorkomen.
            builder.Entity<OutfitItem>()
                .HasOne(oi => oi.ClothingItem)
                .WithMany(c => c.OutfitItems)
                .HasForeignKey(oi => oi.ClothingItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Voorkomt dubbele categorienamen.
            builder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();
        }
    }
}