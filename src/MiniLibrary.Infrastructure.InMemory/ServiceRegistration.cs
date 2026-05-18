using MiniLibrary.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace MiniLibrary.Infrastructure.InMemory;

public static class ServiceRegistration
{
    /// <summary>Register in-memory repository adapters (singleton = shared store for CLI session).</summary>
    public static IServiceCollection AddMiniLibraryInMemory(this IServiceCollection services)
    {
        services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
        services.AddSingleton<ICatalogBookRepository, InMemoryCatalogBookRepository>();
        services.AddSingleton<IBookCopyRepository, InMemoryBookCopyRepository>();
        return services;
    }
}
