using NoteApp.LogWorker;
using Microsoft.Extensions.Hosting;
using NoteApp.Infrastructure.Repositories;
using NoteApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NoteApp.Infrastructure;
using NoteApp.Domain.Repositories;

var builder = Host.CreateApplicationBuilder(args);

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql("Host=192.168.10.207;Port=5432;Database=noteapp;Username=daily;Password=kYRCPmh2Kj6BxOicbsd2k51R");
});

// DI Service
builder.Services.AddScoped<ILogRepository, LogRepository>();

// RabbitMQ Worker
builder.Services.AddHostedService<RabbitMqLogWorker>();

var host = builder.Build();
host.Run();
