using System.ComponentModel;
using SYSCH.Application;
using SYSCH.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//AGREGAR REGLAS DE CORS
var MisReglasCors = "ReglasCors";

builder.Services.AddCors(option =>
    option.AddPolicy(name: MisReglasCors,
    builder =>
    {
        builder.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    }));


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddServicesApplication();
builder.Services.AddServicesInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "SYSCH"));
}
app.UseCors(MisReglasCors);

app.UseAuthorization();

app.MapControllers();

app.Run();
