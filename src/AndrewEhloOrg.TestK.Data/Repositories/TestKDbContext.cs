using System.Reflection;
using Microsoft.EntityFrameworkCore;
using VirtoCommerce.Platform.Data.Infrastructure;

namespace AndrewEhloOrg.TestK.Data.Repositories;

public class TestKDbContext : DbContextBase
{
    public TestKDbContext(DbContextOptions<TestKDbContext> options)
        : base(options)
    {
    }

    protected TestKDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<TestKEntity>().ToTable("TestK").HasKey(x => x.Id);
        //modelBuilder.Entity<TestKEntity>().Property(x => x.Id).HasMaxLength(IdLength).ValueGeneratedOnAdd();

        switch (Database.ProviderName)
        {
            case "Pomelo.EntityFrameworkCore.MySql":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestK.Data.MySql"));
                break;
            case "Npgsql.EntityFrameworkCore.PostgreSQL":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestK.Data.PostgreSql"));
                break;
            case "Microsoft.EntityFrameworkCore.SqlServer":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestK.Data.SqlServer"));
                break;
        }
    }
}
