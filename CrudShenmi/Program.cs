using CrudShenmi.Data;
using CrudShenmi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// CADENA DE CONEXION A LA BASE DE DATOS
var conString = builder.Configuration.GetConnectionString("Conection") ??
     throw new InvalidOperationException("Connection string 'Conection'" +
    " not found.");

// DbContext para CRUD
builder.Services.AddDbContext<ShenmiContext>(options
            => options.UseMySql(conString, Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb")));

//DbContext para Identity
builder.Services.AddDbContext<ApplicationDbContext>(options
            => options.UseMySql(conString, ServerVersion.AutoDetect(conString)));

// 5. Identity (NUEVO)
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    // Reglas de contrase�a relajadas para desarrollo:
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();







// 1. MVC y Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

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
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
