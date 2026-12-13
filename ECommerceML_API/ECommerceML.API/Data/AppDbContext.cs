using ECommerceML.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceML.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<OnlineShopperSession> OnlineShopperSessions { get; set; }

        public DbSet<Prediction> Predictions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Prediction>(entity =>
            {
                entity.ToTable("predictions");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.Id)
                    .HasColumnName("id");

                entity.Property(p => p.SessionId)
                    .HasColumnName("sessionid");

                entity.Property(p => p.PredictionResult)
                    .HasColumnName("prediction");

                entity.Property(p => p.Probability)
                    .HasColumnName("probability");

                entity.Property(p => p.ModelName)
                    .HasColumnName("modelname");

                entity.Property(p => p.CreatedAt)
                    .HasColumnName("createdat");

                entity.HasOne(p => p.Session)
                    .WithMany(s => s.Predictions)
                    .HasForeignKey(p => p.SessionId);
            });
        }
    }
}