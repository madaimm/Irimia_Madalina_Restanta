using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Restanta.Models;

namespace Irimia_Madalina_Restanta.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Property> Properties { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<OccupancyStatus> OccupancyStatuses { get; set; }
        public DbSet<PropertyFeature> PropertyFeatures { get; set; }
    }
}