using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Session02.Configurations;
using Session02.Models;

namespace Session02
{
    internal class ApplicationDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase=EFCoreG02;Trusted_Connection=true;TrustServerCertificate=true");
        }
        #region DbSet
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Car> Cars { get; set; }
        #endregion
        #region FluentAPIS
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Employee>().Property(E => E.Name)
            //     .HasColumnType("varchar")
            //     .HasMaxLength(200)
            //     .HasColumnName("EmployeeName");
            //----------------------------
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees").HasKey(E => E.Id);
                entity.Property(E => E.Name)
                 .HasColumnType("varchar")
                 .HasMaxLength(200)
                 .HasColumnName("EmployeeName");

                entity.Property(E => E.Address).HasMaxLength(300);

                entity.Property(E => E.Salary).HasColumnType("decimal(9,2)");

            });
            modelBuilder.ApplyConfiguration<Course>(new CourseConfigurations());
            #region One To One RelationShip
            //modelBuilder.Entity<Employee>()
            //    .HasOne<Car>(E => E.EmployeeCar)
            //    .WithOne(C => C.CarOwner)
            //    .HasForeignKey<Car>(C => C.EmployeeId)
            //    .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
        #endregion
    }
}
