namespace KasperCollege.Web.Models;

public class StaffMember
{
    public int Id { get; set; }
    public string Department { get; set; } = "";
    public string LeadContact { get; set; } = "";
    public string Email { get; set; } = "";
    public string Extension { get; set; } = "";
}
