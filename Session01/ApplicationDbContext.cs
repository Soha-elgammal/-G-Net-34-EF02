using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Session01.Models;

namespace Session01
{
    internal class ApplicationDbContext:DbContext
    {
        //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        //{

        //}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase=EFCoreG02;Trusted_Connection=true;TrustServerCertificate=true");
        }
        #region DbSet
        public DbSet<Product> Products { get; set; }
        #endregion
    }
}
