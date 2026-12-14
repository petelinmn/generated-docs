// Example: the entity and the input model.
// Module: blazor/18-security (advanced)
using System.ComponentModel.DataAnnotations;

namespace Examples;

public sealed class Ex04_Account
{
    public string Name { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public sealed class Ex04_ProfileInput
{
    [Required, StringLength(50)]
    public string Name { get; set; } = "";
}
