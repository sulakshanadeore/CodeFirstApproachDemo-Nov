using Microsoft.EntityFrameworkCore;

namespace CodeFirstApproachDemo.Models
{
    public class HRContext:DbContext
    {
        public HRContext(DbContextOptions<HRContext> options):base(options)
        {
                
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().
                ToTable(tb => tb.HasCheckConstraint("ck_empsal", "Salary between 10000 and 90000"));


            modelBuilder.Entity<Employee>().Property(e => e.EmpName).HasMaxLength(40);

            modelBuilder.Entity<Employee>().ToTable(e=>e.HasCheckConstraint("ck_namelength","len(EmpName)>=5"));

            modelBuilder.Entity<Employee>().ToTable(e => e.HasCheckConstraint("ck_namelength1", "len(EmpName)<=40"));

            modelBuilder.Entity<Employee>().HasOne<Department>().WithMany().HasForeignKey(e=>e.Deptno).OnDelete(DeleteBehavior.Cascade);


        }
    }
}
