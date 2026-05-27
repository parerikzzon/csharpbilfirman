using Microsoft.EntityFrameworkCore;
using bilfirman.Models;

/// <summary>
/// DbContext (Database Context) är hjärtat i Entity Framework Core (EF Core).
/// Du kan se denna klass som en "bro" eller en "översättare" mellan din C#-kod och SQL-databasen.
/// Istället for att skriva rå SQL-kod (som SELECT eller INSERT), så pratar vi med denna klass.
/// </summary>
public class CarDbContext : DbContext // ': DbContext' betyder att vår klass ärver alla smarta databasfunktioner från Microsofts inbyggda verktyg.
{
    /// <summary>
    /// KONSTRUKTOR: Denna körs igång när applikationen startar och databasanslutningen skapas.
    /// </summary>
    /// <param name="options">Innehåller inställningar för databasen, t.ex. vilken databasmotor vi använder (MySQL) och vår Connection String.</param>
    public CarDbContext(DbContextOptions<CarDbContext> options)
        : base(options) // ': base(options)' betyder att vi skickar vidare dessa inställningar till Microsofts inbyggda grundklass (DbContext) så att den vet hur den ska koppla upp sig.
    {
        // Denna lämnas tom eftersom Microsofts inbyggda kod sköter resten av grovjobbet i bakgrunden.
    }

    /// <summary>
    /// Ett 'DbSet' representerar en tabell i din databas.
    /// </summary>
    // Genom att skriva detta säger vi till EF Core: 
    // "Jag vill ha en tabell i databasen som heter 'Cars', och varje rad i den tabellen ska följa strukturen i min 'Car'-modell (id, brand, model osv)."
    // Det är denna vi använder i controllern när vi skriver t.ex. `_context.Cars.ToList()`
    public DbSet<Car> Cars { get; set; }
}