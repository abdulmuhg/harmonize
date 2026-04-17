using Harmonize.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<HarmonizeDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("Default") ?? "Host=localhost;Database=harmonize;Username=harmonize;Password=harmonize"));
var app = builder.Build();
app.Run();
