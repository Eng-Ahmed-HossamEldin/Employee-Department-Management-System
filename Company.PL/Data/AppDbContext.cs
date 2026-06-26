//using Company.DAL.Entity;
//using Company.PL.Models;
//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;

//namespace Company.DAL.Data.Dbcontext
//{
//    public class CompanyDBContext : IdentityDbContext<Users>
//    {
//        public CompanyDBContext(DbContextOptions<CompanyDBContext> options) : base(options)
//        {
//        }

//        // Application-specific tables
//        public DbSet<Department> Departments { get; set; }
//        public DbSet<Employee> Employees { get; set; }

//        // Users table already comes from IdentityDbContext<Users>
//        // But if you want to access it explicitly:
//        public DbSet<Users> Users { get; set; }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            if (!optionsBuilder.IsConfigured)
//            {
//                optionsBuilder.UseSqlServer(
//                    "Server=. ; Database=company ; Trusted_Connection=true ; TrustServerCertificate=true"
//                );
//            }
//        }
//    }
//}
