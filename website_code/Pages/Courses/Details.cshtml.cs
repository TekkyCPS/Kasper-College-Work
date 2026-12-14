using KasperCollege.Web.Data;
using KasperCollege.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KasperCollege.Web.Pages.Courses;

public class DetailsModel : PageModel
{
    private readonly KasperContext _db;

    public DetailsModel(KasperContext db)
    {
        _db = db;
    }

    public Course Course { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var course = await _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (course is null)
        {
            return NotFound();
        }

        Course = course;
        return Page();
    }
}
