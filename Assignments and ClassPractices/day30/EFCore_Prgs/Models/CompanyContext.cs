using Microsoft.EntityFrameworkCore;

namespace EFCoreExample.Models
{
    public class CompanyContext : DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options)
        {

        }

        public DbSet<Department> Department { get; set; }

        public DbSet<Employee> Employee { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
{
    entity.Property(e => e.Designation)
        .IsRequired()
        .HasMaxLength(50)
        .IsUnicode(false);

    entity.Property(e => e.Name)
        .IsRequired()
        .HasMaxLength(100)
        .IsUnicode(false);

    // ✅ Correct foreign key mapping
    entity.HasOne(d => d.Department)
        .WithMany(p => p.Employees)
        .HasForeignKey(d => d.DepartmentId)  // use FK property
        .OnDelete(DeleteBehavior.ClientSetNull)
        .HasConstraintName("FK_Employee_Department");
});

        }
    } 
}