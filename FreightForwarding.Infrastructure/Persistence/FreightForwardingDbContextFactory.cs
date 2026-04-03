using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FreightForwarding.Infrastructure.Persistence;

public class FreightForwardingDbContextFactory : IDesignTimeDbContextFactory<FreightForwardingDbContext>
{
    public FreightForwardingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FreightForwardingDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FreightForwardingDb;Trusted_Connection=True;TrustServerCertificate=True;");
        return new FreightForwardingDbContext(optionsBuilder.Options);
    }
}
