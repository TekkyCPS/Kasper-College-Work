using System.Text.Json;
using KasperCollege.Web.Models;

namespace KasperCollege.Web.Data;

public static class DbSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static void Seed(KasperContext db, string contentRoot)
    {
        if (!db.Courses.Any())
        {
            db.Courses.AddRange(Load<Course>(contentRoot, "courses.json"));
        }

        if (!db.Staff.Any())
        {
            db.Staff.AddRange(Load<StaffMember>(contentRoot, "staff.json"));
        }

        db.SaveChanges();
    }

    private static List<T> Load<T>(string contentRoot, string file)
    {
        var path = Path.Combine(contentRoot, "Data", "Seed", file);
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
    }
}
