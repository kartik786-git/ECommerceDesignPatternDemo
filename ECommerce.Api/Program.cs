using ECommerce.Core.Data;
using ECommerce.Core.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ECommerceDbConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


using (var initializationScope = app.Services.CreateScope())
{
    var services = initializationScope.ServiceProvider;
    try
    {
        var databaseContext = services.GetRequiredService<ECommerceDbContext>();

        // Creates the local SQL database and tables if they do not exist yet
        databaseContext.Database.EnsureCreated();

        // Seed standard catalog products if the table is freshly created
        if (!databaseContext.Products.Any())
        {
            databaseContext.Products.AddRange(
                new DbProduct { Name = "Developer Ultrawide Monitor", Price = 599.99m, StockLevel = 12 },
                new DbProduct { Name = "Ergonomic Office Chair", Price = 349.50m, StockLevel = 8 },
                new DbProduct { Name = "Mechanical Wireless Keyboard", Price = 129.99m, StockLevel = 45 }
            );
            databaseContext.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while preparing or seeding the SQL database.");
    }
}
    app.Run();
