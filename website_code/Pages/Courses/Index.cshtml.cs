using KasperCollege.Web.Data;
using KasperCollege.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KasperCollege.Web.Pages.Courses;

public class IndexModel : PageModel
{
    private readonly KasperContext _db;

    public IndexModel(KasperContext db)
    {
        _db = db;
    }

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Level { get; set; } = "all";

    [BindProperty(SupportsGet = true)]
    public string Subject { get; set; } = "all";

    [BindProperty(SupportsGet = true)]
    public bool RecruitingOnly { get; set; }

    public List<Course> Results { get; private set; } = new();

    public int Total { get; private set; }

    public async Task OnGetAsync()
    {
        Total = await _db.Courses.CountAsync();

        var query = _db.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(Q))
        {
            var term = Q.Trim().ToLower();
            query = query.Where(c =>
                c.Title.ToLower().Contains(term) ||
                c.Summary.ToLower().Contains(term) ||
                (c.UcasCode != null && c.UcasCode.ToLower().Contains(term)));
        }

        if (Level != "all")
        {
            query = query.Where(c => c.Level == Level);
        }

        if (Subject != "all")
        {
            query = query.Where(c => c.Subject == Subject);
        }

        if (RecruitingOnly)
        {
            query = query.Where(c => !c.NoLongerRecruiting);
        }

        Results = await query.OrderBy(c => c.Title).ToListAsync();
    }
}
