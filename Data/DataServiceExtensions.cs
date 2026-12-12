using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public static class DataServiceExtensions
{
    public static IServiceCollection AddGestorData(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var connection = configuration.GetConnectionString("Gestor")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:Gestor. Configúrala con: dotnet user-secrets set.");
        var seedFile = Path.Combine(environment.ContentRootPath, "datos", "inicial.json");

        return services.AddDbContextPool<GestorDbContext>(options => options
            .UseSqlServer(connection, sql => sql.EnableRetryOnFailure())
            .UseSeeding((db, _) => InitialExpensesSeeder.Seed(db, seedFile)));
    }
}
