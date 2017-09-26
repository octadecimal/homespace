using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Assembly-CSharp.Models
{
    public partial class HomespaceDbContext : DbContext
    {
        public virtual DbSet<DbItem> DbItem { get; set; }
        public virtual DbSet<DbMine> DbMine { get; set; }
        public virtual DbSet<DbShip> DbShip { get; set; }
        public virtual DbSet<DbTask> DbTask { get; set; }
        public virtual DbSet<DbUser> DbUser { get; set; }

        // Unable to generate entity type for table 'dbo.DbShipModule'. Please see the warning messages.

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer(@Configuration.GetConnectionString("Homespace"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DbItem>(entity =>
            {
                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbItem)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbInventoryItem_DbUser");
            });

            modelBuilder.Entity<DbMine>(entity =>
            {
                entity.Property(e => e.Resource0Quantity).HasColumnName("Resource0_Quantity");

                entity.Property(e => e.Resource0Type).HasColumnName("Resource0_Type");

                entity.Property(e => e.Resource1Quantity).HasColumnName("Resource1_Quantity");

                entity.Property(e => e.Resource1Type).HasColumnName("Resource1_Type");

                entity.Property(e => e.Resource2Quantity).HasColumnName("Resource2_Quantity");

                entity.Property(e => e.Resource2Type).HasColumnName("Resource2_Type");
            });

            modelBuilder.Entity<DbShip>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbShip)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbShip_DbUser");
            });

            modelBuilder.Entity<DbUser>(entity =>
            {
                entity.Property(e => e.Mail)
                    .IsRequired()
                    .HasColumnType("nchar(64)");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnType("nchar(32)");

                entity.Property(e => e.Password).HasColumnType("nchar(64)");
            });
        }
    }
}
