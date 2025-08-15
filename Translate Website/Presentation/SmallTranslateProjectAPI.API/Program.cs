using Microsoft.Extensions.DependencyInjection;
using SmallTranslateProjectApi.Application.Repositories.UserRepository;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectApi.Persistance.Concretes.UserRepository;
using SmallTranslateProjectApi.Persistance.ServiceRegistration;
using SmallTranslateProjectAPI.API.Mapping;
using System.Reflection;
using SmallTranslateProjectApi.Application;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://localhost:7233/") 
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddPersistanceService();

builder.Services.AddAutoMapper(typeof(GeneralMapping).Assembly);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

app.UseCors("AllowFrontend");
// Configure the HTTP request pipeline. 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
