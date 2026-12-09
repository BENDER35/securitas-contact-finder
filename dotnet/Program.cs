using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using CsvHelper;
using CsvHelper.Configuration;

namespace SecuritasContactos;

public class ContactData { public int Id { get; set; } public string CountryCode { get; set; } = ""; public string Country { get; set; } = ""; public string Organization { get; set; } = ""; public string Category { get; set; } = ""; public string Name { get; set; } = ""; public string Service { get; set; } = ""; public string Phone { get; set; } = ""; public string Email { get; set; } = ""; public string Address { get; set; } = ""; public string City { get; set; } = ""; public string Website { get; set; } = ""; public string SourceUrl { get; set; } = ""; public string Notes { get; set; } = ""; }

public class PersonData { public int Id { get; set; } public string Name { get; set; } = ""; public string Role { get; set; } = ""; public string Organization { get; set; } = ""; public string CountryCode { get; set; } = ""; public string Country { get; set; } = ""; public string Area { get; set; } = ""; public string Email { get; set; } = ""; public string Phone { get; set; } = ""; public string Address { get; set; } = ""; public string Website { get; set; } = ""; public string SourceUrl { get; set; } = ""; public string Bio { get; set; } = ""; public string Notes { get; set; } = ""; }

public class SourceData { public int Id { get; set; } public string Title { get; set; } = ""; public string Url { get; set; } = ""; public string Type { get; set; } = ""; public string LastChecked { get; set; } = ""; public string Notes { get; set; } = ""; }

class Program
{
    static async Task Main(string[] args)
    {
        string? command = null;
        var searchTerms = new List<string>();
        string? countryFilter = null;
        string? categoryFilter = null;
        string? areaFilter = null;
        string? format = "table";
        int limit = 50;
        string? dataDir = null;

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--help" || args[i] == "-h") { ShowHelp(); return; }
            else if (args[i] == "--version" || args[i] == "-V") { Console.WriteLine("Securitas Contact Finder 1.0.0"); return; }
            else if (args[i] == "--check-sources") { CheckSources(); return; }
            else if (args[i] == "--data" && i + 1 < args.Length) { dataDir = args[++i]; }
            else if (args[i] == "--country" && i + 1 < args.Length) { countryFilter = args[++i]; }
            else if (args[i] == "--category" && i + 1 < args.Length) { categoryFilter = args[++i]; }
            else if (args[i] == "--area" && i + 1 < args.Length) { areaFilter = args[++i]; }
            else if (args[i] == "--format" && i + 1 < args.Length) { format = args[++i]; }
            else if (args[i] == "--limit" && i + 1 < args.Length && int.TryParse(args[++i], out var l)) { limit = l; }
            else if (args[i] == "search" || args[i] == "contacts" || args[i] == "people") { command = args[i]; }
            else if (!args[i].StartsWith("--") && !args[i].StartsWith("-") && command != null) { searchTerms.Add(args[i]); }
        }

        if (dataDir == null)
        {
            dataDir = Environment.GetEnvironmentVariable("SECURITAS_DATA");
            if (dataDir == null)
            {
                var execDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (execDir != null) { dataDir = Path.GetFullPath(Path.Combine(execDir, "..\\..\\data")); }
            }
        }

        var contacts = LoadContacts(dataDir);
        var people = LoadPeople(dataDir);

        if (command == "check-sources") { CheckSources(); return; }

        if (command == "contacts" || command == null)
        {
            var r = SearchContacts(searchTerms.ToArray(), contacts, countryFilter, categoryFilter, limit);
            if (r.Length > 0) PrintContactResults(r, format, searchTerms, limit);
            else if (command == null) Console.WriteLine("No hay contactos encontrados.");
        }

        if (command == "people" || command == null)
        {
            var r = SearchPeople(searchTerms.ToArray(), people, countryFilter, areaFilter, limit);
            if (r.Length > 0) PrintPeopleResults(r, format, searchTerms, limit);
            else if (command == null) Console.WriteLine("No hay personas de referencia encontradas.");
        }

        if (command == null)
        {
            if (contacts.Length > 0 || people.Length > 0)
            {
                Console.WriteLine("=== Securitas Contact Finder ===");
                Console.WriteLine($"Contactos: {contacts.Length}");
                Console.WriteLine($"Personas: {people.Length}");
                Console.WriteLine("Use ./PoliciaContactos search <termino> para buscar.");
                Console.WriteLine("Use ./PoliciaContactos --help para ver comandos.");
            }
            else { Console.WriteLine("No hay datos disponibles."); }
        }
    }

    static ContactData[] LoadContacts(string? dataDir)
    {
        if (dataDir != null && Directory.Exists(dataDir))
        {
            var p = Path.Combine(dataDir, "contacts.csv");
            if (File.Exists(p)) return LoadContactsFromCsv(p);
        }
        return new ContactData[0];
    }

    static PersonData[] LoadPeople(string? dataDir)
    {
        if (dataDir != null && Directory.Exists(dataDir))
        {
            var p = Path.Combine(dataDir, "people.csv");
            if (File.Exists(p)) return LoadPeopleFromCsv(p);
        }
        return new PersonData[0];
    }

    static ContactData[] LoadContactsFromCsv(string p)
    {
        var cfg = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            MissingFieldFound = null
        };
        var r = new List<ContactData>();
        using (var sr = new StreamReader(p))
        using (var cv = new CsvReader(sr, cfg))
        {
            cv.Read(); cv.ReadHeader();
            while (cv.Read())
            {
                r.Add(new ContactData
                {
                    Id = cv.GetField<int>("id"),
                    CountryCode = cv.GetField<string>("country_code"),
                    Country = cv.GetField<string>("country"),
                    Organization = cv.GetField<string>("organization"),
                    Category = cv.GetField<string>("category"),
                    Name = cv.GetField<string>("name"),
                    Service = cv.GetField<string>("service"),
                    Phone = cv.GetField<string>("phone"),
                    Email = cv.GetField<string>("email"),
                    Address = cv.GetField<string>("address"),
                    City = cv.GetField<string>("city"),
                    Website = cv.GetField<string>("website"),
                    SourceUrl = cv.GetField<string>("source_url"),
                    Notes = cv.GetField<string>("notes")
                });
            }
        }
        return r.ToArray();
    }

    static PersonData[] LoadPeopleFromCsv(string p)
    {
        var cfg = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            MissingFieldFound = null
        };
        var r = new List<PersonData>();
        using (var sr = new StreamReader(p))
        using (var cv = new CsvReader(sr, cfg))
        {
            cv.Read(); cv.ReadHeader();
            while (cv.Read())
            {
                r.Add(new PersonData
                {
                    Id = cv.GetField<int>("id"),
                    Name = cv.GetField<string>("name"),
                    Role = cv.GetField<string>("role"),
                    Organization = cv.GetField<string>("organization"),
                    CountryCode = cv.GetField<string>("country_code"),
                    Country = cv.GetField<string>("country"),
                    Area = cv.GetField<string>("area"),
                    Email = cv.GetField<string>("email"),
                    Phone = cv.GetField<string>("phone"),
                    Address = cv.GetField<string>("address"),
                    Website = cv.GetField<string>("website"),
                    SourceUrl = cv.GetField<string>("source_url"),
                    Bio = cv.GetField<string>("bio"),
                    Notes = cv.GetField<string>("notes")
                });
            }
        }
        return r.ToArray();
    }

    static ContactData[] SearchContacts(string[] t, ContactData[] a, string? cf, string? cat, int lim)
    {
        var q = a.AsQueryable();
        if (!string.IsNullOrEmpty(cf)) q = q.Where(c => c.Country.Equals(cf, StringComparison.OrdinalIgnoreCase) || c.CountryCode.Equals(cf, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(cat)) q = q.Where(c => c.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
        if (t.Any()) { var lt = t.Select(x => x.ToLowerInvariant()).ToArray(); q = q.Where(c => lt.All(term => c.Name.ToLowerInvariant().Contains(term) || c.Organization.ToLowerInvariant().Contains(term) || c.City.ToLowerInvariant().Contains(term) || c.Phone.ToLowerInvariant().Contains(term) || c.Email.ToLowerInvariant().Contains(term))); }
        return q.Take(lim).ToArray();
    }

    static PersonData[] SearchPeople(string[] t, PersonData[] a, string? cf, string? af, int lim)
    {
        var q = a.AsQueryable();
        if (!string.IsNullOrEmpty(cf)) q = q.Where(p => p.Country.Equals(cf, StringComparison.OrdinalIgnoreCase) || p.CountryCode.Equals(cf, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(af)) q = q.Where(p => p.Area.Equals(af, StringComparison.OrdinalIgnoreCase));
        if (t.Any()) { var lt = t.Select(x => x.ToLowerInvariant()).ToArray(); q = q.Where(p => lt.All(term => p.Name.ToLowerInvariant().Contains(term) || p.Role.ToLowerInvariant().Contains(term) || p.Organization.ToLowerInvariant().Contains(term) || p.Email.ToLowerInvariant().Contains(term))); }
        return q.Take(lim).ToArray();
    }

    static void PrintContactResults(ContactData[] r, string f, List<string> st, int l)
    {
        if (f == "json")
        {
            Console.WriteLine("{\"query\": \"" + string.Join(" ", st) + "\", \"count\": " + r.Length + ", \"data_origin\": \"embedded\", \"results\": [");
            for (int i = 0; i < r.Length; i++)
            {
                var c = r[i]; Console.WriteLine("    { \"id\": " + c.Id + ", \"country_code\": \"" + c.CountryCode + "\", \"country\": \"" + c.Country + "\", \"organization\": \"" + c.Organization + "\", \"category\": \"" + c.Category + "\", \"name\": \"" + c.Name + "\", \"service\": \"" + c.Service + "\", \"phone\": \"" + c.Phone + "\", \"email\": \"" + c.Email + "\", \"address\": \"" + c.Address + "\", \"city\": \"" + c.City + "\", \"website\": \"" + c.Website + "\", \"source_url\": \"" + c.SourceUrl + "\", \"notes\": \"" + c.Notes + "\" }" + (i < r.Length - 1 ? "," : "") );
            }
            Console.WriteLine("]}");
        }
        else if (f == "csv")
        {
            Console.WriteLine("id,country_code,country,organization,category,name,service,phone,email,address,city,website,source_url,notes");
            for (int i = 0; i < r.Length; i++) { var c = r[i]; Console.WriteLine($"{c.Id},{c.CountryCode},{c.Country},{c.Organization},{c.Category},{c.Name},{c.Service},{c.Phone},{c.Email},{c.Address},{c.City},{c.Website},{c.SourceUrl},{c.Notes}"); }
        }
        else
        {
            Console.WriteLine($"{"ID",-5} {"Country",-8} {"Organization",-20} {"Category",-15} {"Name",-25} {"Phone",-15} {"Email",-30}");
            Console.WriteLine(new string('-', 98));
            for (int i = 0; i < Math.Min(r.Length, l); i++) { var c = r[i]; Console.WriteLine($"{c.Id,-5} {c.CountryCode,-8} {c.Organization,-20} {c.Category,-15} {c.Name,-25} {c.Phone,-15} {c.Email,-30}"); }
        }
    }

    static void PrintPeopleResults(PersonData[] r, string f, List<string> st, int l)
    {
        if (f == "json")
        {
            Console.WriteLine("{\"query\": \"" + string.Join(" ", st) + "\", \"count\": " + r.Length + ", \"data_origin\": \"embedded\", \"results\": [");
            for (int i = 0; i < r.Length; i++)
            {
                var p = r[i]; Console.WriteLine("    { \"id\": " + p.Id + ", \"name\": \"" + p.Name + "\", \"role\": \"" + p.Role + "\", \"organization\": \"" + p.Organization + "\", \"country\": \"" + p.Country + "\", \"area\": \"" + p.Area + "\", \"email\": \"" + p.Email + "\", \"phone\": \"" + p.Phone + "\", \"address\": \"" + p.Address + "\", \"website\": \"" + p.Website + "\", \"source_url\": \"" + p.SourceUrl + "\", \"bio\": \"" + p.Bio + "\" }" + (i < r.Length - 1 ? "," : "") );
            }
            Console.WriteLine("]}");
        }
        else if (f == "csv")
        {
            Console.WriteLine("id,name,role,organization,country_code,country,area,email,phone,address,website,source_url,bio,notes");
            for (int i = 0; i < r.Length; i++) { var p = r[i]; Console.WriteLine($"{p.Id},{p.Name},{p.Role},{p.Organization},{p.CountryCode},{p.Country},{p.Area},{p.Email},{p.Phone},{p.Address},{p.Website},{p.SourceUrl},{p.Bio},{p.Notes}"); }
        }
        else
        {
            Console.WriteLine($"{"ID",-5} {"Name",-25} {"Role",-15} {"Organization",-20} {"Area",-12} {"Phone",-15} {"Email",-25}");
            Console.WriteLine(new string('-', 97));
            for (int i = 0; i < Math.Min(r.Length, l); i++) { var p = r[i]; Console.WriteLine($"{p.Id,-5} {p.Name,-25} {p.Role,-15} {p.Organization,-20} {p.Area,-12} {p.Phone,-15} {p.Email,-25}"); }
        }
    }

    static void CheckSources()
    {
        Console.WriteLine("Comprobando fuentes...");
        var cfg = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            MissingFieldFound = null
        };
        var sources = new List<SourceData>();
        var asm = Assembly.GetExecutingAssembly();
        using (var stream = asm.GetManifestResourceStream("SecuritasContactos.data.sources.csv"))
        {
            if (stream != null)
            {
                using (var reader = new StreamReader(stream))
                using (var cv = new CsvReader(reader, cfg))
                {
                    cv.Read(); cv.ReadHeader();
                    while (cv.Read())
                    {
                        sources.Add(new SourceData { Id = cv.GetField<int>("id"), Title = cv.GetField<string>("title"), Url = cv.GetField<string>("url"), Type = cv.GetField<string>("type"), LastChecked = cv.GetField<string>("last_checked"), Notes = cv.GetField<string>("notes") });
                    }
                }
            }
        }
        var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(20) };
        foreach (var s in sources)
        {
            try
            {
                var resp = http.GetAsync(s.Url).Result;
                if (resp.IsSuccessStatusCode) Console.WriteLine($"[OK ({ (int)resp.StatusCode })] {s.Title}");
                else Console.WriteLine($"[{(int)resp.StatusCode}] {s.Title} - {resp.ReasonPhrase}");
            }
            catch (Exception ex) { Console.WriteLine($"[ERROR] {s.Title} - {ex.Message}"); }
        }
        Console.WriteLine("=== Fin ===");
    }

    static void ShowHelp()
    {
        Console.WriteLine("=== Securitas Contact Finder ===");
        Console.WriteLine("Comandos: search <termino>, contacts, people, sources, check-sources, stats, version, help");
        Console.WriteLine("Opciones: --country, --category, --area, --type, --limit, --format, --lang, --data");
        Console.WriteLine("Ejemplos: ./PoliciaContactos search \"Securitas\"; ./PoliciaContactos search Madrid --type contacts --country ES; ./PoliciaContactos people --area board --format json; ./PoliciaContactos contacts --country MX --format csv; ./PoliciaContactos check-sources");
    }
}
