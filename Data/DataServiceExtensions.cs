using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public static class DataServiceExtensions
{
    public static IServiceCollection AddGestorData(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("Gestor")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:Gestor. Configúrala con: dotnet user-secrets set.");

        return services.AddDbContextPool<GestorDbContext>(options => options
            .UseSqlServer(connection, sql => sql.EnableRetryOnFailure()));
    }
}
