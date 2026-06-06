using Aplication.Interfaces.Repositories;
using Aplication.Interfaces.Services;
using Infrastructure.Persistance;
using Infrastructure.Persistance.Repositories;
using Infrastructure.Persistance.Services;
using Microsoft.EntityFrameworkCore;
using WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<IDealerRepository, DealerRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IDealerService, DealerService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IDealerService, DealerService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<ICityService, CityService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<LoggingMiddleware>();
app.MapControllers();
app.Run();