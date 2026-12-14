using KasperCollege.Web.Data;
using KasperCollege.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KasperCollege.Web.Pages;

public class StaffDirectoryModel : PageModel
{
    private readonly KasperContext _db;

    public StaffDirectoryModel(KasperContext db)
    {
        _db = db;
    }

    public List<StaffMember> Staff { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Staff = await _db.Staff.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
    }
}
