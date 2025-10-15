using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PayrollPro.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;

namespace PayrollPro.DataSeeder;

[DependsOn(
    typeof(PayrollProEntityFrameworkCoreModule)
)]
public class SeedDataModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = configuration.GetConnectionString("Default");
        });
    }
}

public class Program
{
    public static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        using var application = await AbpApplicationFactory.CreateAsync<SeedDataModule>(options =>
        {
            options.Services.ReplaceConfiguration(configuration);
            options.UseAutofac();
        });
        
        await application.InitializeAsync();

        var dataSeeder = application.ServiceProvider.GetRequiredService<IDataSeeder>();
        await dataSeeder.SeedAsync(new DataSeedContext()
            .WithProperty(IdentityDataSeedContributor.AdminEmailPropertyName, "admin@abp.io")
            .WithProperty(IdentityDataSeedContributor.AdminPasswordPropertyName, "1q2w3E*"));

        Console.WriteLine("Data seeded successfully!");
        await application.ShutdownAsync();
    }
}