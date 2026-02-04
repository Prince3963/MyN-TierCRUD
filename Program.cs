using Microsoft.EntityFrameworkCore;
using MyN_TierCRUD.Data;
using MyN_TierCRUD.Repositories.Implementations;
using MyN_TierCRUD.Repositories.Interfaces;
using MyN_TierCRUD.Services.Implementations;
using MyN_TierCRUD.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Database connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("default")));


//Dependency injection
builder.Services.AddScoped<IProducts, ProductRepo>();
builder.Services.AddScoped<IProductImplemantation, ProductImplementations>();

var app = builder.Build();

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
