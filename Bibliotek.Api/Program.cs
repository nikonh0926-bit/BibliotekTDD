using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Bibliotek.Core.Repository;
using Bibliotek.Api.Repository;
using Bibliotek.Api.Data;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();


builder.Services.AddDbContext<BibliotekDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
));

builder.Services.AddScoped<
IBookRepository, 
EfBibliotekRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

app.UseHttpsRedirection();

app.MapControllers();
app.Urls.Add("http://0.0.0.0:80");

app.Run();
