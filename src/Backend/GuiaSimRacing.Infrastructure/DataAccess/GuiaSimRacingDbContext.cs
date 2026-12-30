using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess;

internal class GuiaSimRacingDbContext : DbContext
{
    public GuiaSimRacingDbContext(DbContextOptions<GuiaSimRacingDbContext> options) : base(options)
    {
    }

    public DbSet<Component> Components { get; set; }
    public DbSet<WheelBase> WheelBases { get; set; }
    public DbSet<SteeringWheel> SteeringWheels { get; set; }
    public DbSet<Pedal> Pedals { get; set; }
    public DbSet<Shifter> Shifters { get; set; }
    public DbSet<Handbrake> Handbrakes { get; set; }
    public DbSet<Accessory> Accessories { get; set; }
    public DbSet<Cockpit> Cockpits { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<MonitorStand> MonitorStands { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductComponent> ProductComponents { get; set; }
    public DbSet<Compatibility> Compatibilities { get; set; }
    public DbSet<CatalogImport> CatalogImports { get; set; }
    public DbSet<Comparison> Comparisons { get; set; }
    public DbSet<ComparisonProduct> ComparisonProducts { get; set; }
    public DbSet<Setup> Setups { get; set; }
    public DbSet<SetupProduct> SetupProducts { get; set; }
    public DbSet<Seller> Sellers { get; set; }
    public DbSet<Listing> Listings { get; set; }
    public DbSet<PriceSnapshot> PriceSnapshots { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GuiaSimRacingDbContext).Assembly);
    }
}
