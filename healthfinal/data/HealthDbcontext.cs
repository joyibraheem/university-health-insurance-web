using Microsoft.EntityFrameworkCore;
using UniversityHealthInsurance.Models;

namespace UniversityHealthInsurance.Data
{
    public class HealthDbContext : DbContext
    {
        public HealthDbContext(DbContextOptions<HealthDbContext> options) : base(options) { }
        public DbSet<ChatMessageModel> ChatMessages { get; set; }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<HealthInsuranceModel> HealthInsurances { get; set; }
        public DbSet<VirtualConsultationModel> VirtualConsultations { get; set; }
        public DbSet<NotificationModel> Notifications { get; set; }
        public DbSet<PreventiveHealthAlertModel> PreventiveHealthAlerts { get; set; }
        public DbSet<SocialLogin> SocialLogins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserModel>()
                .HasMany(u => u.Certificates)
                .WithOne(h => h.User)
                .HasForeignKey(h => h.UserID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserModel>()
              .HasMany(u => u.SocialLogins)
              .WithOne(s => s.User)
              .HasForeignKey(s => s.UserID)
              .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModel>()
                .HasMany(u => u.HealthInsurances)
                .WithOne(h => h.User)
                .HasForeignKey(h => h.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModel>()
               .HasMany(u => u.VirtualConsultations)
               .WithOne(vc => vc.User)
               .HasForeignKey(vc => vc.UserID)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModel>()
                .HasMany(u => u.Notifications)
                .WithOne(n => n.User)
               .HasForeignKey(n => n.UserID)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModel>()
                .HasMany(u => u.PreventiveHealthAlerts)
                .WithOne(p => p.User)
               .HasForeignKey(p => p.UserID)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<UserModel>()
                .HasIndex(u => u.Email)
               .IsUnique();

            modelBuilder.Entity<UserModel>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<SocialLogin>(entity =>
            {
                entity.HasKey(e => e.SocialLoginID);
                entity.Property(e => e.ProviderName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ProviderID).IsRequired().HasMaxLength(100);
            });
        }
    }    
}        
         