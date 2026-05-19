using Microsoft.EntityFrameworkCore;

namespace CLOUDIce1.Data
{
    public class CLOUDIce1Context(DbContextOptions<CLOUDIce1Context> options) : DbContext(options)
    {
        public DbSet<CLOUDIce1.Models.Movie> Movie { get; set; } = default!;
    }

}