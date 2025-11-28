using CongestionTax.Application.Services;
using CongestionTax.Core.Interfaces;
using CongestionTax.Infrastructure.Data;
using CongestionTax.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("SQLiteConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(connectionString);
});
builder.Services.AddScoped<ITollFeeRepository, TollFeeRepository>();
builder.Services.AddScoped<ICongestionTaxService, CongestionTaxService>();
builder.Services.AddScoped<DatabaseSeeder>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// -----------------------------
// AUTO-MIGRATION + SEED
// -----------------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Data");
    if (!Directory.Exists(dbPath))
        Directory.CreateDirectory(dbPath);

    var context = services.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();

    var seeder = services.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}


app.Run();
