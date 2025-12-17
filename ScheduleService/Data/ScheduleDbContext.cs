using Microsoft.EntityFrameworkCore;
using TeachCRM.ScheduleService.Models;

namespace TeachCRM.ScheduleService.Data
{
    public class ScheduleDbContext : DbContext
    {
        public ScheduleDbContext(DbContextOptions<ScheduleDbContext> options) : base(options) { }

        public DbSet<Schedule> Schedules { get; set; }
    }
}
