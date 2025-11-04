// Builder
using Scalar.AspNetCore; // <-- Ligne ajoutée pour activer Scalar
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Application
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); //<-- Ligne ajoutée pour activer Scalar
    SeedData.Initialize();
}
app.UseHttpsRedirection();
app.MapControllers();
app.Run();


