using CrudTestImSoftware.Api.Extensions;
using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Interfaces;
using CrudTestImSoftware.Core.Application.Services;
using CrudTestImSoftware.Core.Application.Services.Base;
using CrudTestImSoftware.Core.Domain.Entities;
using CrudTestImSoftware.Infrastucture.Repositories.Base;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.RegisterDbContext();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddTransient<UserService>();
builder.Services.AddScoped<ICustomMapper<UserDto, User>, CustomUserMapper>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));
builder.Services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
{
    builder.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
}));
var app = builder.Build();
app.ExecuteMigrations();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("MyPolicy");
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
