using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Homespace.Server.Models
{
    public partial class HomespaceDbContext : DbContext
    {
        public virtual DbSet<DbExplorationTask> DbExplorationTask { get; set; }
        public virtual DbSet<DbUser> DbUser { get; set; }

        public HomespaceDbContext(DbContextOptions<HomespaceDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DbExplorationTask>(entity =>
            {
                entity.HasOne(d => d.UserNavigation)
                    .WithMany(p => p.DbExplorationTask)
                    .HasForeignKey(d => d.User)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DbExplorationTask_DbUser");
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
