using KasperCollege.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<KasperContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("KasperDb")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KasperContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db, app.Environment.ContentRootPath);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

app.MapGet("/courses.html", () => Results.Redirect("/Courses"));
app.MapGet("/contact.html", () => Results.Redirect("/Contact"));
app.MapRazorPages();

app.Run();
