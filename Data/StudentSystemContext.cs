using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Data
{
    internal class StudentSystemContext : DbContext
    {
        public DbSet<Model.Student> Students { get; set; }
        public DbSet<Model.Cousre> Cousres { get; set; }
        public DbSet<Model.HomeWork> HomeWorks { get; set; }
        public DbSet<Model.Resourse> Resourses { get; set; }
        public DbSet<Model.StudentCourse> StudentCourses { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-IRRUHA5;Initial Catalog=StudentSystem;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Multi Subnet Failover=False");
            
        }
    }
}
