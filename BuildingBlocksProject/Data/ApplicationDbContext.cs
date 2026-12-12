using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocksProject.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
    public DbSet<BuildingBlocksProject.Domain.HistoricalSale> HistoricalSale { get; set; } = default!;
    public DbSet<BuildingBlocksProject.Domain.Appointment> Appointment { get; set; } = default!;
    public DbSet<BuildingBlocksProject.Domain.SellingRequest> SellingRequest { get; set; } = default!;
    public DbSet<BuildingBlocksProject.Domain.Property> Property { get; set; } = default!;
    public DbSet<BuildingBlocksProject.Domain.RealEstateAgent> RealEstateAgent { get; set; } = default!;
    }
}
