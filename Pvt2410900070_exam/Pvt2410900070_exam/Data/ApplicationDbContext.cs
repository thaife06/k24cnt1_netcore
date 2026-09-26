using Microsoft.EntityFrameworkCore;
using Pvt2410900070_exam.Models;

namespace Pvt2410900070_exam.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<PvtStudent> PvtStudents => Set<PvtStudent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PvtStudent>(entity =>
        {
            entity.ToTable("PvtStudent");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PvtName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PvtGender).HasMaxLength(10).IsRequired();
            entity.Property(e => e.PvtBirthDay).HasColumnType("date");
            entity.Property(e => e.PvtEmail).HasMaxLength(150);
            entity.Property(e => e.PvtPhone).HasMaxLength(20);
            entity.Property(e => e.PvtActive).HasDefaultValue(true);
        });
    }
}
