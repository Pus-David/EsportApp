using EsportApp;
using System.Globalization;

List<Jatekos> jatekosok = new List<Jatekos>();
foreach (var sor in File.ReadAllLines("jatekosok.txt").Skip(1))
{
    string[] adatok = sor.Split("|");
    Jatekos j = new Jatekos(
        adatok[0],
        adatok[1],
        adatok[2],
        adatok[3],
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );

    jatekosok.Add(j);
}

Console.WriteLine($"Beolvasott játékosok száma: {jatekosok.Count} fő");



Console.WriteLine("\n1. Szűrés és egyedi értékek:");

int aktivDb = jatekosok.Where(j => j.Aktiv == true && j.Pontszam >= 2500).Count();

Console.WriteLine($"Aktív, legalább 2500 pontos játékosok: {aktivDb} fő");

var jatekok = jatekosok.Select(j => j.Jatek).Distinct();

Console.WriteLine("Versenyben szereplő játékok: " + string.Join(", ", jatekok));



Console.WriteLine("\n2. Top 3 ranglista (pontszám szerint):");

var top3 = jatekosok.OrderByDescending(j => j.Pontszam).Take(3);

foreach (var j in top3)
{
    Console.WriteLine(j);
}



Console.WriteLine("\n3. Aggregációs statisztikák:");

int osszesGyozelem = jatekosok.Sum(j => j.Gyozelmek);
double atlag = jatekosok.Average(j => j.Pontszam);
int maxPont = jatekosok.Max(j => j.Pontszam);
int minPont = jatekosok.Min(j => j.Pontszam);

Console.WriteLine($"Összes győzelem a bajnokságban: {osszesGyozelem} db");
Console.WriteLine($"Átlagos pontszám: {atlag.ToString("F1", new CultureInfo("hu-HU"))} pont");
Console.WriteLine($"Legmagasabb pontszám: {maxPont} pont");
Console.WriteLine($"Legalacsonyabb pontszám: {minPont} pont");



Console.WriteLine("\n4. Elemkeresés és szélsőértékek:");

var legtobbGyozelem = jatekosok.MaxBy(j => j.Gyozelmek);

Console.WriteLine($"Legtöbb győzelem: {legtobbGyozelem.JatekosNev} ({legtobbGyozelem.Gyozelmek} győzelem)");

var legkevesebbPont = jatekosok.MinBy(j => j.Pontszam);

Console.WriteLine($"Legkevesebb pont: {legkevesebbPont.JatekosNev} ({legkevesebbPont.Pontszam} pont)");

var keresett = jatekosok.SingleOrDefault(j => j.Azonosito == "PL-104");

if (keresett != null)
{
    Console.WriteLine($"PL-104 azonosítójú játékos: {keresett.JatekosNev} ({keresett.Csapat})");
}

var inaktivCS2 = jatekosok.FirstOrDefault(j => j.Jatek == "CS2" && !j.Aktiv);

if (inaktivCS2 != null)
{
    Console.WriteLine($"Első inaktív CS2 játékos: {inaktivCS2.JatekosNev}");
}



Console.WriteLine("\n5. Logikai vizsgálatok:");

bool van3400 = jatekosok.Any(j => j.Pontszam >= 3400);

Console.WriteLine($"Van 3400 pont feletti játékos: {(van3400 ? "Igen" : "Nem")}");

bool mindenki5 = jatekosok.All(j => j.Gyozelmek >= 5);

Console.WriteLine($"Mindenkinek van legalább 5 győzelme: {(mindenki5 ? "Igen" : "Nem")}");

List<string> csapatok = jatekosok.Select(j => j.Csapat).ToList();

bool vanPhantom = csapatok.Contains("PhantomSquad");

Console.WriteLine($"Szerepel a PhantomSquad csapat: {(vanPhantom ? "Szerepel" : "Nem szerepel")}");



Console.WriteLine("\n6. Csapatonkénti összesítés:");

var csoportok = jatekosok.GroupBy(j => j.Csapat);

foreach (var csapat in csoportok)
{
    Console.WriteLine($"- {csapat.Key}: {csapat.Count()} fő | Összpontszám: {csapat.Sum(j => j.Pontszam)} pont");
}



var aktivJatekosok = jatekosok
    .Where(j => j.Aktiv)
    .OrderBy(j => j.JatekosNev)
    .Select(j => $"{j.JatekosNev};{j.Csapat};{j.Pontszam}");

File.WriteAllLines("aktiv_jatekosok.txt", aktivJatekosok);

Console.WriteLine("\nAz aktiv_jatekosok.txt fájl sikeresen elkészült.");