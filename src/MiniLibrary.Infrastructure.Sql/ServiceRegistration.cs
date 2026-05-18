using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniLibrary.Application.Queries;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Infrastructure.Sql.Queries;
using MiniLibrary.Infrastructure.Sql.Repositories;

namespace MiniLibrary.Infrastructure.Sql;

public static class ServiceRegistration
{
    public static IServiceCollection AddMiniLibrarySql(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<MiniLibraryDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IMemberRepository, EfMemberRepository>();
        services.AddScoped<ICatalogBookRepository, EfCatalogBookRepository>();
        services.AddScoped<IBookCopyRepository, EfBookCopyRepository>();
        services.AddScoped<ILibraryQueries, EfLibraryQueries>();

        return services;
    }
}
