using OfficeApp;
using Microsoft.EntityFrameworkCore;
using OfficeApp.Services.Abstraction;
using OfficeApp.Services.Implementation;
using Microsoft.AspNetCore.Identity;
using OfficeApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(config => 
{
    config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


builder.Services.AddIdentity<IdentityUser, IdentityRole>(x =>
{
    x.Password.RequiredLength = 8;
    x.Password.RequireUppercase = true;
    x.Password.RequireLowercase = true;
    x.Password.RequireNonAlphanumeric = false;
    x.Password.RequiredUniqueChars = 1;
    x.Password.RequireDigit = true;

    x.User.RequireUniqueEmail = true;
    x.Lockout.AllowedForNewUsers = false;

}).AddDefaultTokenProviders().AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(x =>
{
    x.Cookie.Name = "Identity";
    x.LoginPath = "/Account/Login";
    x.LogoutPath = "/Account/Logout";
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IDepartmentService, DepartmentService>();
/*builder.Services.AddScoped<IEmployeeService, EmployeeService>();*/

/*builder.WebHost.UseUrls("http://0.0.0.0:5000");*/

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to c hange this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

/*app.Use((x, next) =>
{
    Console.WriteLine($"Request IP: {x.Connection.LocalIpAddress.MapToIPv4().ToString()}");
    return next();
});*/


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
