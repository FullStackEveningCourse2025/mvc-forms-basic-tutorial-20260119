using System.ComponentModel.DataAnnotations;

namespace mvc_forms_20260119.Models;

public class ContactFormModelx
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Message { get; set; }
}

public class ContactFormModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, ErrorMessage = "Name must be 50 characters or fewer.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 500 characters.")]
    public string? Message { get; set; }
}
