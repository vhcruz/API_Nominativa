using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NominativaProject.Data;
using NominativaProject.EmpleadosMapper;
using NominativaProject.Repositorio;
using NominativaProject.Repositorio.IRepositorio;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDBContext>(opciones => 
                                opciones.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSQL")));

//Agregand los repoistorios
builder.Services.AddScoped<IEmpleadoRepositorio, EmpleadoRepositorio>();
builder.Services.AddAutoMapper(typeof(EmpleadosMapper));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
}
else
{
    app.UseSwaggerUI(opciones => { opciones.RoutePrefix = ""; });
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
