using KasperCollege.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace KasperCollege.Web.Data;

public class KasperContext : DbContext
{
    public KasperContext(DbContextOptions<KasperContext> options) : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<StaffMember> Staff => Set<StaffMember>();
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
}
