using Microsoft.EntityFrameworkCore;

namespace LearningDotNet.Server.Models;

public class BikeStoreContext: DbContext
{
    public DbSet<Bike> Bikes { get; set; }
// alright so trying to understand, but BikeStoreContext is an empty constructor...

// i guess you need the options, now I'm going to program.cs to add a service before the application builds
    public BikeStoreContext(DbContextOptions options):base(options)
    {
        
    }
}