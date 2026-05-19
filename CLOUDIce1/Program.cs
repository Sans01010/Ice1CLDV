using Microsoft.EntityFrameworkCore;
using CLOUDIce1.Data;
using CLOUDIce1.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CLOUDIce1Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CLOUDIce1Context") ?? throw new InvalidOperationException("Connection string 'CLOUDIce1Contextt' not found.")));
var connectionString = builder.Configuration.GetConnectionString("CLOUDIce1Context") ?? throw new InvalidOperationException("Connection string 'CLOUDIce1Context' not found.");

builder.Services.AddDbContext<CLOUDIce1Context>(options => options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    SeedData.Initialize(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
