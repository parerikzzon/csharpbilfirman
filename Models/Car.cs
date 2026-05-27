using System;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bilfirman.Models;

/// <summary>
/// Denna klass kallas för en "Modell". Den har två uppgifter:
/// 1. Den är en ritning för hur en "Bil" ser ut i vår C#-kod.
/// 2. Den talar om för Entity Framework hur motsvarande tabell ser ut i databasen.
/// </summary>
[Table("car")] // ANNOTATION: Talar om för EF Core att tabellen i MySQL heter "car" med små bokstäver, även om klassen heter "Car" med stort C.
public class Car
{
    // EF Core är smart: Om en egenskap heter 'Id' eller 'CarId' fattar den automatiskt 
    // att detta är tabellens Primary Key (Unikt ID som räknas upp automatiskt: 1, 2, 3...).
    public int Id { get; set; }

    [Required(ErrorMessage = "Du måste fylla i bilens märke.")]        // VALIDERING & DATABAS: Gör fältet obligatoriskt i formulär, och sätter "NOT NULL" i databasen.
    [Column("brand")] // ÖVERSÄTTNING: Säger att i C# heter det 'Brand' (Stort B), men i databasen heter kolumnen 'brand' (litet b).
    public string Brand { get; set; } = ""; // '= "";' förhindrar att fältet blir "null" i C# innan vi hunnit skriva något, vilket minskar risken för krascher.

    [Required(ErrorMessage = "Du måste fylla i bilens modell.")]
    [Column("model")]
    public string Model { get; set; } = "";

    [Required(ErrorMessage = "Du måste fylla i bilens årsmodell.")]
    [Column("year")]
    public int Year { get; set; } // Eftersom 'int' är ett tal kan det aldrig vara tomt (null). Det blir automatiskt 0 om man inte skriver något.

    [Required(ErrorMessage = "Du måste fylla i regnummer på bilen.")]
    [Column("reg_number")]
    public string RegNumber { get; set; } = "";

    // Tecknet '?' efter DateTime betyder att detta fält är "Nullable" (får vara tomt).
    // Om vi inte skickar med något datum i C#, kommer databasen själv att få sätta sitt standardvärde (t.ex. CURRENT_TIMESTAMP).
    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; } 
}

