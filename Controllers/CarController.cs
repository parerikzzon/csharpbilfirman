using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using MySqlConnector;
using bilfirman.Models;

using Microsoft.AspNetCore.Authorization; // JÄTTEVIKTIGT: Detta namespace behövs för att [Authorize] ska fungera!


namespace bilfirman.Controllers;
/// <summary>
/// En Controller fungerar som en "trafikpolis" i MVC-mönstret.
/// Den tar emot anrop från webbläsaren, pratar med databasen (Modellen) 
/// och bestämmer vilken HTML-sida (Vyn) som ska visas för användaren.
/// </summary>
public class CarController : Controller
{
    // Vi skapar en privat variabel för att hålla reda på vår databasanslutning.
    // 'readonly' betyder att vi bara får ge den ett värde när klassen skapas (i konstruktorn).
    private readonly CarDbContext _context;


    /// <summary>
    /// KONSTRUKTOR: Körs automatiskt så fort någon surfar in på /Car.
    /// Här använder vi "Dependency Injection" (DI). Istället för att vi själva skapar 
    /// en anslutning med 'new', så ber vi ASP.NET Core att skicka in en färdigkoppling (_context).
    /// Det gör koden lättare att testa och underhålla.
    /// </summary>
    //För att injicera CarDBContext så att vi kan anvädna EF för databakopplignen
    public CarController(CarDbContext context)
    {
        _context = context; // Vi sparar ner den inskickade databasen i vår privata variabel.
    }

    // GET: CarController
    
    public ActionResult Index()
    {

        var cars = new List<Car>();

        string connectionString = "server=localhost;database=testdb;user=appuser;password=1234;";

        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string sql = "SELECT * FROM car";

            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                
                    while (reader.Read())
                    {
                        cars.Add(new Car
                        {
                            Id = reader.GetInt32("id"),
                            Brand = reader.GetString("brand"),
                            Model = reader.GetString("model"),
                            Year = reader.GetInt32("year"),
                            RegNumber = reader.GetString("reg_number")
                        });
                    }

                
            }
        }

        return View(cars);

    }
    //för EF db koppling mot databsen behvöer int sker ege slq etc
    //kom ihåg att
    //1 installerar genom at stå i bilfirma rottmapen, där Program.cs finns
    //dotnet add package Pomelo.EntityFrameworkCore.MySql
    //dotnet add package Microsoft.EntityFrameworkCore
    //dotnet add package Microsoft.EntityFrameworkCore.Tools

    //2 Skapa CarDBContext.cs i Models mappen
    //3 lägg in connectionstring till db i appsettings.json


    /*
    "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=testdb;user=appuser;password=1234;"
        }
    }
    //4 Registrera DbContext i Program.cs
    /*
    using Microsoft.EntityFrameworkCore;

    builder.Services.AddDbContext<CarDbContext>(options =>
        options.UseMySql(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));
    */
    /// <summary>
    /// GET: /Car/Index
    /// Denna metod hämtar alla bilar och visar upp dem på startskärmen för bilar.
    /// </summary>
    // 'async' och 'Task<IActionResult>' betyder att metoden är asynkron.
    // Det gör att webbservern kan jobba med andra anrop medan vi väntar på svar från databasen.
    public async Task<IActionResult> Index2()
    {
        // 1. Vi pratar med databasen via EF Core. 
        // 'await' betyder: "Vänta här tills databasen har hämtat klart alla bilar".
        // ToListAsync() omvandlar tabellen i databasen till en vanlig lista i C#.
        var cars = await _context.Cars.ToListAsync();
        // 2. Vi skickar listan med bilar till Vyn (Index.cshtml).
        // Vyn kommer sedan att loopa igenom denna lista och bygga HTML-tabellen som användaren ser.
        return View("Index2", cars);
    }

    // GET: Visa formulär
    public IActionResult Create()
    {
        return View(); // Returnerar vyn "Create.cshtml" (det tomma formuläret)
    }

    /// <summary>
    /// POST: /Car/Create
    /// Denna metod aktiveras först när användaren har fyllt i formuläret och klickat på "Spara".
    /// </summary>
    [HttpPost] // Säger till servern att denna metod tar emot data (skickad via POST-metoden).
    [ValidateAntiForgeryToken] // Ett viktigt säkerhetsfilter som förhindrar "CSRF-attacker" (att hackare skickar fejkad data i användarens namn).
    /*
    // [Bind] kan användas, men i modern kod föredras ofta unika ViewModels (DTOs) 
    // för att undvika "Over-Posting"-attacker. Men detta fungerar utmärkt för grunden:
    */
    public async Task<IActionResult> Create([Bind("Brand,Model,Year,RegNumber")] Car car)
    {
        // [Bind] ovan är en säkerhetsåtgärd. Den bestämmer exakt vilka fält från formuläret 
        // som får sparas i vårt Car-objekt, så att ingen kan skicka med extra "hemlig" data.

        // 1. Kontrollera valideringen (t.ex. om årsmodell måste vara ett nummer, eller om fält saknas).
        // ModelState kollar mot de regler du har satt upp i din Car.cs-modell (t.ex. [Required]).
        if (ModelState.IsValid)
        {
            _context.Cars.Add(car); // Förbered EF Core på att en ny bil ska läggas till.
            await _context.SaveChangesAsync(); // Nu körs själva SQL-kommandot (INSERT INTO...) mot databasen på riktigt.
            // Vi skickar tillbaka användaren till listan (Index2-metoden ovan) så de ser sin nya bil.
            return RedirectToAction(nameof(Index2));
        }
        // Om användaren skrev fel, skickar vi tillbaka dem till formuläret.
        // Vi skickar med 'car' (det de skrev) så att deras text ligger kvar i fälten!
        return View(car);
    }

    // =================================================================
// 1. GET: Car/Edit/5
// Denna metod körs när användaren klickar på "Redigera" för en specifik bil.
// Den letar upp bilen i databasen och visar upp ett ifyllt formulär.
// LÅST: Endast användare som har loggat in och fått rollen "Admin" slipper in här!
// Om en vanlig "User" eller utloggad försöker, stoppas de automatiskt av ASP.NET.
// =================================================================
[Authorize(Roles = "Admin")]
public async Task<IActionResult> Edit(int? id)
{
    // Säkerhetskoll: Om inget ID skickades med i webbadressen ger vi felmeddelandet "404 Not Found"
    if (id == null)
    {
        return NotFound();
    }

    // Vi letar upp bilen i databasen som har just detta ID
    var car = await _context.Cars.FindAsync(id);

    // Om bilen inte hittas (t.ex. om någon skrivit in ett ID som inte finns i adressfältet)
    if (car == null)
    {
        return NotFound();
    }

    // Vi skickar med den hittade bilen till Vyn, så att textrutorna blir ifyllda med bilens nuvarande data
    return View(car);
}
// =================================================================
// 2. POST: Car/Edit/5
// Denna metoden aktiveras när användaren klickar på "Spara ändringar" i formuläret.
// LÅST: Endast användare som har loggat in och fått rollen "Admin" slipper in här!
    // Om en vanlig "User" eller utloggad försöker, stoppas de automatiskt av ASP.NET.
// =================================================================
[Authorize(Roles = "Admin")]
[HttpPost]
[ValidateAntiForgeryToken] // Säkerhetsfilter mot CSRF-attacker
public async Task<IActionResult> Edit(int id, [Bind("Id,Brand,Model,Year,RegNumber,CreatedAt")] Car car)
{
    // Säkerhetskoll: ID:t i webbadressen måste matcha ID:t på bilen vi försöker spara
    if (id != car.Id)
    {
        return NotFound();
    }

    // Vi kontrollerar så att alla valideringsregler (t.ex. [Required] och årsmodell) stämmer
    if (ModelState.IsValid)
    {
        try
        {
            // Vi uppdaterar 'UpdatedAt' till klockslaget just NU eftersom bilen precis ändrades
            car.UpdatedAt = DateTime.Now;

            // Berätta för EF Core att detta objekt har ändrats och ska uppdateras i databasen
            _context.Update(car);
            
            // Kör själva SQL-kommandot (UPDATE car SET...) mot databasen
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Om två personer skulle redigera samma bil exakt samtidigt skyddar detta mot krascher
            if (!CarExists(car.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        // När allt är sparat skickas användaren tillbaka till listan
        return RedirectToAction(nameof(Index2));
    }

    // Om valideringen misslyckades (t.ex. tomma fält), visa formuläret igen med felmeddelandena
    return View(car);
}


[Authorize(Roles = "Admin")]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    var car = await _context.Cars.FindAsync(id);

    if (car != null)
    {
        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction(nameof(Index2));
}

// GET: Car/Details/5
public async Task<IActionResult> Details(int? id)
{
    if (id == null)
    {
        return NotFound();
    }

    var car = await _context.Cars
        .FirstOrDefaultAsync(m => m.Id == id);

    if (car == null)
    {
        return NotFound();
    }

    return View(car);
}

// En liten hjälpmetod som används i try-catch blocket för Edit metoden för att kolla om en bil finns
private bool CarExists(int id)
{
    return _context.Cars.Any(e => e.Id == id);
}







}

