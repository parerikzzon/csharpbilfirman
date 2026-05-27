using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims; // Jätteviktigt för ClaimTypes
using System.Text.Json;
using System.IO;

namespace bilfirman.Controllers;

public class AccountController : Controller
{
    // GET: Account/Login
    public IActionResult Login()
    {
        return View();
    }

    // POST: Account/Login
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        // FIX 1: Vi använder det fullständiga namnet System.IO.Path och System.IO.File
        // för att inte krocka med MVC:s inbyggda File-metod.
        string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

        if (!System.IO.File.Exists(filePath))
        {
            ViewBag.Error = "Systemfel: users.json kunde inte hittas på servern!";
            return View();
        }

        string jsonText = await System.IO.File.ReadAllTextAsync(filePath);

        // FIX 2: Denna hittar nu JsonUser-klassen eftersom den ligger längst ner i samma fil.
        var userList = JsonSerializer.Deserialize<List<JsonUser>>(jsonText);

        // Leta efter användaren
        var user = userList?.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        if (user == null)
        {
            ViewBag.Error = "Felaktig e-postadress eller lösenord!";
            return View();
        }

        // FIX 3: Genom att säkerställa 'using System.Security.Claims;' i toppen
        // så förstår C# exakt att det är text-strängar vi vill skicka in här.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index2", "Car");
    }

    // GET: Account/Logout
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index2", "Car");
    }
    // GET: Account/AccessDenied
    public IActionResult AccessDenied()
    {
        return View();
    }
}

// FIX 2 (fortsättning): Vi lägger klassen här, utanför Controller-klassen men 
// inuti samma namespace, så att AccountController har full koll på den!
public class JsonUser
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "";
}