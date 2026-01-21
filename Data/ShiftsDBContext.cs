using Microsoft.EntityFrameworkCore;
using ShiftAPI.Models;

namespace ShiftAPI.Data
{
    public class ShiftsDBContext: DbContext
    {
        public ShiftsDBContext(DbContextOptions options): base(options)
        {

        }

        public DbSet<Shift> Shifts { get; set; }
    }
}
