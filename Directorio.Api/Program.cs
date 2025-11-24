using Directorio.Domain.Repositories;
using Directorio.Domain.Services;
using Directorio.Infrastructure.Data;
using Directorio.Infrastructure.Repositories;
using Directorio.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// BD embebida SQLite
builder.Services.AddDbContext<DirectorioDbContext>(options =>
    options.UseSqlite("Data Source=directorio.db"));

// Repositorios
builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();

// Servicios de negocio
builder.Services.AddScoped<IDirectorioService, DirectorioService>();
builder.Services.AddScoped<IVentasService, VentasService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DirectorioDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();