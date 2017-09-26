using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Homespace.Server.Models
{
    public partial class HomespaceDbContext : DbContext
    {
        public virtual DbSet<DbItem> DbItem { get; set; }
        public virtual DbSet<DbMine> DbMine { get; set; }
        public virtual DbSet<DbShip> DbShip { get; set; }
        public virtual DbSet<DbShipModule> DbShipModule { get; set; }
        public virtual DbSet<DbTask> DbTask { get; set; }
        public virtual DbSet<DbUser> DbUser { get; set; }

        public HomespaceDbContext(DbContextOptions<HomespaceDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DbItem>(entity =>
            {
                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbItem)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbItem_DbUser");
            });

            modelBuilder.Entity<DbMine>(entity =>
            {
                entity.Property(e => e.Resource0Quantity).HasColumnName("Resource0_Quantity");

                entity.Property(e => e.Resource0Type).HasColumnName("Resource0_Type");

                entity.Property(e => e.Resource1Quantity).HasColumnName("Resource1_Quantity");

                entity.Property(e => e.Resource1Type).HasColumnName("Resource1_Type");

                entity.Property(e => e.Resource2Quantity).HasColumnName("Resource2_Quantity");

                entity.Property(e => e.Resource2Type).HasColumnName("Resource2_Type");

                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbMine)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbMine_DbUser");
            });

            modelBuilder.Entity<DbShip>(entity =>
            {
                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbShip)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbShip_DbUser");
            });

            modelBuilder.Entity<DbShipModule>(entity =>
            {
                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbShipModule)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbShipModule_DbUser");
            });

            modelBuilder.Entity<DbTask>(entity =>
            {
                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbTask)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbTask_DbUser");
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
