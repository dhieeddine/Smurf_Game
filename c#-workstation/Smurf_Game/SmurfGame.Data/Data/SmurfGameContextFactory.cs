using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SmurfGame.Data.Data;

public class SmurfGameContextFactory : IDesignTimeDbContextFactory<SmurfGameContext>
{
    public SmurfGameContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SmurfGameContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=SmurfGameDb;Trusted_Connection=True;TrustServerCertificate=True;");

        return new SmurfGameContext(optionsBuilder.Options);
    }
}