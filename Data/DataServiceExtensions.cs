using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public static class DataServiceExtensions
{
    private const string ConnectionName = "DatabaseConnection";

    public static IServiceCollection AddGestorData(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString(ConnectionName)
            ?? throw new InvalidOperationException($"Falta ConnectionStrings:{ConnectionName}. Configúrala con: dotnet user-secrets set.");

        return services.AddDbContextPool<GestorDbContext>(options => options
            .UseSqlServer(connection, sql => sql.EnableRetryOnFailure())
            .UseSeeding((context, _) => DatabaseLogin.Ensure(context, configuration[DatabaseLogin.PasswordKey])));
    }
}
