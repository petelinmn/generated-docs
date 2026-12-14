// Example: the model of the registration form with DataAnnotations rules.
// Module: blazor/07-forms-and-validation (basics)
using System.ComponentModel.DataAnnotations;

namespace Examples;

public sealed class RegisterModel
{
    [Required(ErrorMessage = "Name is required"), StringLength(20, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Range(18, 120, ErrorMessage = "Age must be 18-120")]
    public int Age { get; set; } = 18;

    [Required(ErrorMessage = "Choose a plan")]
    public string? Plan { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Accept the terms")]
    public bool Accept { get; set; }
}
