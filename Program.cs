using BincomTest.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//##############################################
var configuration = builder.Configuration;
var connectionString = configuration.GetConnectionString("Context");
builder.Services.AddDbContext<Context>(s =>
{
    s.UseSqlServer(connectionString);
    s.EnableSensitiveDataLogging();
}, ServiceLifetime.Scoped);

builder.Services.AddDbContext<Context>(
    s =>
    {
        s.UseSqlServer(connectionString);
        s.EnableSensitiveDataLogging();
    },
    ServiceLifetime.Scoped
);
//###############################################

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
