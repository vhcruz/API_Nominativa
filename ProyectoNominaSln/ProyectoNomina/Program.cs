/*var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();*/

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProyectoNomina.Data;
using ProyectoNomina.EmpleadosMapper;
using ProyectoNomina.Repositorio;
using ProyectoNomina.Repositorio.IRepositorio;
using ProyectoNomina.Repositorio;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDBContext>(opciones =>
                                opciones.UseSqlServer(builder.Configuration.GetConnectionString("CoxnexionSQL")));

//Agregand los repoistorios
builder.Services.AddScoped<IEmpleadoRepositorio, EmpleadoRepositorio>();

Type type = typeof(EmpleadosMapper);

builder.Services.AddAutoMapper(typeof(EmpleadosMapper));


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

