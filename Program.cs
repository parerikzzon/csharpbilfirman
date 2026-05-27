//för databa koppling mot mariadb
using Microsoft.EntityFrameworkCore;
using bilfirman.Models; // eller där din CarDbContext ligger
using Microsoft.AspNetCore.Authentication.Cookies;//för cookie baser inloggning


var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddControllersWithViews();

//för databskopplingen:
builder.Services.AddDbContext<CarDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))//connstionstiern tilldb finns i appsettings.json
    ));

// 1. Slå på Cookie-inloggning. 
// Om en utloggad person försöker nå [Authorize], skickas de automatiskt till /Account/Login
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";//vilken är vår login 
    });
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

// 2. Aktivera säkerheten (Viktigt att dessa ligger i denna ordning!)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
