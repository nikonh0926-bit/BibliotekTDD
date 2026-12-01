using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Bibliotek.Core.Repository;
using Bibliotek.Api.Repository;
using Bibliotek.Api.Data;
using Bibliotek.Api.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();


builder.Services.AddDbContext<BibliotekDbContext>(options =>
options.UseNpgsql(
    builder.Configuration.GetConnectionString("Default")
));

builder.Services.AddScoped<
IBookRepository, 
EfBibliotekRepository>();

builder.Services.AddScoped<
ITokenReader, 
TokenReader>();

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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BibliotekDbContext>();
    db.Database.Migrate();
}

app.Run();
