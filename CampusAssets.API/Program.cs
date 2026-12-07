using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using CampusAssets.API;
using CampusAssets.Domain.Contracts;
using CampusAssets.Infrastructure.Data;
using CampusAssets.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);
var configured = builder.Configuration.GetConnectionString("Catalog");
if (string.IsNullOrWhiteSpace(configured))
{
    var data = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
    Directory.CreateDirectory(data);
    configured = new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(data, "assets.db"),
        ForeignKeys = true
    }.ToString();
}
else
{
    configured = new SqliteConnectionStringBuilder(configured) { ForeignKeys = true }.ToString();
}

builder.Services.AddDbContext<CatalogContext>(options => options.UseSqlite(configured));
builder.Services.AddScoped<ICatalogRepository<ClassroomInput, ClassroomView>, ClassroomRepository>();
builder.Services.AddScoped<ICatalogRepository<ResourceInput, ResourceView>, ResourceRepository>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers(options => options.Filters.Add<CatalogExceptionFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<CatalogContext>().Database.MigrateAsync();
}

await app.RunAsync();
