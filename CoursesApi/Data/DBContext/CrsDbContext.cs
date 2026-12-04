using CoursesApi.Entites;
using Microsoft.EntityFrameworkCore;
using System;

namespace CoursesApi.Data.DBContext
{
    public class CrsDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public CrsDbContext(DbContextOptions options) : base(options)
        {

        }

    }
}
