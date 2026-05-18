using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application.Catalog;
using MiniLibrary.Application.Copies;
using MiniLibrary.Application.Lending;
using MiniLibrary.Application.Members;
using MiniLibrary.Infrastructure.Sql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MiniLibrary")
    ?? "Data Source=minilibrary.db";

builder.Services.AddMiniLibrarySql(connectionString);
builder.Services.AddScoped<RegisterMemberHandler>();
builder.Services.AddScoped<AddCatalogBookHandler>();
builder.Services.AddScoped<AddBookCopyHandler>();
builder.Services.AddScoped<LendCopyHandler>();
builder.Services.AddScoped<ReturnCopyHandler>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? ["http://localhost:5173"];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MiniLibraryDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
