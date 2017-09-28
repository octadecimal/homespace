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
            modelBuilder.Entity<DbTask>().Ignore(t => t.Complete);
            modelBuilder.Entity<DbTask>().Ignore(t => t.Progress);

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
                entity.HasOne(d => d.High0Navigation)
                    .WithMany(p => p.DbShipHigh0Navigation)
                    .HasForeignKey(d => d.High0);

                entity.HasOne(d => d.High1Navigation)
                    .WithMany(p => p.DbShipHigh1Navigation)
                    .HasForeignKey(d => d.High1);

                entity.HasOne(d => d.High2Navigation)
                    .WithMany(p => p.DbShipHigh2Navigation)
                    .HasForeignKey(d => d.High2);

                entity.HasOne(d => d.High3Navigation)
                    .WithMany(p => p.DbShipHigh3Navigation)
                    .HasForeignKey(d => d.High3);

                entity.HasOne(d => d.High4Navigation)
                    .WithMany(p => p.DbShipHigh4Navigation)
                    .HasForeignKey(d => d.High4)
                    .HasConstraintName("FK_DbShip_DbShipModule2");

                entity.HasOne(d => d.Low0Navigation)
                    .WithMany(p => p.DbShipLow0Navigation)
                    .HasForeignKey(d => d.Low0);

                entity.HasOne(d => d.Low1Navigation)
                    .WithMany(p => p.DbShipLow1Navigation)
                    .HasForeignKey(d => d.Low1);

                entity.HasOne(d => d.Low2Navigation)
                    .WithMany(p => p.DbShipLow2Navigation)
                    .HasForeignKey(d => d.Low2);

                entity.HasOne(d => d.Low3Navigation)
                    .WithMany(p => p.DbShipLow3Navigation)
                    .HasForeignKey(d => d.Low3);

                entity.HasOne(d => d.Low4Navigation)
                    .WithMany(p => p.DbShipLow4Navigation)
                    .HasForeignKey(d => d.Low4);

                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbShip)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbShip_DbUser");
            });

            modelBuilder.Entity<DbShipModule>(entity =>
            {
                entity.HasOne(d => d.ShipNavigation)
                    .WithMany(p => p.DbShipModule)
                    .HasForeignKey(d => d.Ship)
                    .HasConstraintName("FK_DbShipModule_DbShip");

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
                    .HasMaxLength(64);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Password).HasMaxLength(64);
            });
        }
    }
}
