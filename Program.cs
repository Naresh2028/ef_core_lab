using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using EFCoreLab.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// .NET 10's built-in OpenAPI generation — no Swashbuckle package needed
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // EnsureCreated() for zero-setup convenience in this learning project.
    // See Docs/Migrations-Guide.md for how to switch this to real migrations.
    db.Database.EnsureCreated();
}

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "EF Core Lab — Library API";
});

app.UseAuthorization();
app.MapControllers();

app.Run();
