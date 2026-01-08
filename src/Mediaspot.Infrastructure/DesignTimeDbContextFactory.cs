using Mediaspot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Mediaspot.Infrastructure;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MediaspotDbContext>
{
    public MediaspotDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MediaspotDbContext>();
        optionsBuilder.UseSqlite("Data Source=../../../Mediaspot.db");
        return new MediaspotDbContext(optionsBuilder.Options);
    }
}
