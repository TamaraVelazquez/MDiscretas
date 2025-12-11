using MDiscretas.Repositories;
using MDiscretas.Models.Entities;
using MDiscretas.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<EjerciciosContext>();
builder.Services.AddScoped(typeof(Repository<>));
builder.Services.AddScoped<EjerciciosService>();

var app = builder.Build();

app.UseFileServer();
app.MapControllers();

app.Run();
