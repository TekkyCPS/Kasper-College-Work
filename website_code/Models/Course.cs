namespace KasperCollege.Web.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Level { get; set; } = "";
    public string Subject { get; set; } = "";
    public string AwardName { get; set; } = "";
    public string? UcasCode { get; set; }
    public string? UcasPoints { get; set; }
    public string YearOfEntry { get; set; } = "";
    public string ModeOfAttendance { get; set; } = "";
    public string StudyLength { get; set; } = "";
    public bool HasFoundationYear { get; set; }
    public bool NoLongerRecruiting { get; set; }
}
