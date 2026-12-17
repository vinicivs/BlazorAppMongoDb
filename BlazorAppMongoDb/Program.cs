using BlazorAppMongoDb.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using BlazorAppMongoDb.Models;
using BlazorAppMongoDb.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar classe de configuração
builder.Services.Configure<StartupStoreDatabaseSettings>(
    builder.Configuration.GetSection("StartupStoreDatabase"));

// Registrar serviço MongoDB como Singleton (recomendação oficial)[citation:6][citation:9]
builder.Services.AddSingleton<StartupsService>();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
