using System.ComponentModel.DataAnnotations;
using KasperCollege.Web.Data;
using KasperCollege.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KasperCollege.Web.Pages;

public class ContactModel : PageModel
{
    private readonly KasperContext _db;

    public ContactModel(KasperContext db)
    {
        _db = db;
    }

    [BindProperty]
    public EnquiryInput Input { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var name = Input.Name.Trim();

        _db.Enquiries.Add(new Enquiry
        {
            Name = name,
            Email = Input.Email.Trim(),
            Topic = Input.Topic,
            Message = Input.Message.Trim(),
            CreatedUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        Message = $"Thank you, {name}. Your enquiry has been saved and the team will reply by email.";
        return RedirectToPage();
    }

    public class EnquiryInput
    {
        [Required(ErrorMessage = "Enter your full name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Your name must be between 2 and 100 characters.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address, for example name@example.com.")]
        [StringLength(200)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Choose what your enquiry is about.")]
        public string Topic { get; set; } = "";

        [Required(ErrorMessage = "Enter your message.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Your message must be between 10 and 2000 characters.")]
        public string Message { get; set; } = "";

        [Range(typeof(bool), "true", "true", ErrorMessage = "Tick the box so we can reply to your enquiry.")]
        public bool Consent { get; set; }
    }
}
