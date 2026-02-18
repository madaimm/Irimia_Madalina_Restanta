using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Restanta.Data;

var builder = WebApplication.CreateBuilder(args); // Am șters cuvântul 'app' de aici

// Add services to the container.
builder.Services.AddControllersWithViews(); // Această linie este necesară pentru MVC

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Verifică dacă ai MapStaticAssets, în .NET 8/9 se folosește adesea UseStaticFiles

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();