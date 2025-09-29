using Microsoft.EntityFrameworkCore;
using OnlineBookingMahesh.Models.Entites;

namespace OnlineBookingMahesh.Data
{
    public class MaheshDbContext: DbContext
    {
        public MaheshDbContext(DbContextOptions<MaheshDbContext> Options) : base(Options)
        {
            
        }
        public DbSet<Booking> Bookings { get; set; }    
    }
}
