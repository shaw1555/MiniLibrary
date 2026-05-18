using MiniLibrary.Application.Catalog;
using MiniLibrary.Application.Copies;
using MiniLibrary.Application.Lending;
using MiniLibrary.Application.Members;
using MiniLibrary.Cli;
using MiniLibrary.Infrastructure.InMemory;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddMiniLibraryInMemory();
services.AddSingleton<RegisterMemberHandler>();
services.AddSingleton<AddCatalogBookHandler>();
services.AddSingleton<AddBookCopyHandler>();
services.AddSingleton<LendCopyHandler>();
services.AddSingleton<ReturnCopyHandler>();
services.AddSingleton<CliApp>();

var app = services.BuildServiceProvider().GetRequiredService<CliApp>();
return await app.RunAsync(args);
