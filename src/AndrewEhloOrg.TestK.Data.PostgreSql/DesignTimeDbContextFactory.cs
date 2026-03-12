using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestK.Data.Repositories;

namespace AndrewEhloOrg.TestK.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestKDbContext>
{
    public TestKDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestKDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestKDbContext(builder.Options);
    }
}
