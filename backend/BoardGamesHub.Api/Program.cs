using BoardGamesHub.Application.UseCases.Games;
using BoardGamesHub.Domain.Repositories;
using BoardGamesHub.Infrastructure.Repositories;
using BoardGamesHub.Infrastructure.Persistence.Context;
using BoardGamesHub.Infrastructure.Persistence.Context.SQLite;
using BoardGamesHub.Infrastructure.Persistence.Context.SqlServer;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<IGameRepository, MockGameRepository>();
builder.Services.AddMediatR(cfg =>
{
  cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddAutoMapper(cfg =>
{
  cfg.AddMaps(typeof(BoardGamesHub.Application.UseCases.Games.Queries.GetGamesQueryHandler).Assembly);
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddSQLitePersistence(
    builder.Configuration.GetConnectionString("SQLite"));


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

app.Run();
