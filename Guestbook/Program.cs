using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Guestbook.Data;
using Guestbook.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<GuestbookContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GuestbookContext") ?? throw new InvalidOperationException("Connection string 'GuestbookContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    SeedData.Initialize(services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
