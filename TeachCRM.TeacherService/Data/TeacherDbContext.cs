using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TeachCRM.TeacherService.Models;

namespace TeachCRM.TeacherService.Data
{
    public class TeacherDbContext : DbContext
    {
        public TeacherDbContext(DbContextOptions<TeacherDbContext> options) : base(options) { }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}
