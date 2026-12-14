// Example: an asynchronous validation attribute, new in .NET 11.
// Module: blazor/07-forms-and-validation (advanced)
using System.ComponentModel.DataAnnotations;

namespace Examples;

public interface INameDirectory
{
    Task<bool> IsTakenAsync(string name, CancellationToken cancellationToken);
}

public sealed class FreeNameAttribute : AsyncValidationAttribute
{
    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        var directory = (INameDirectory)context.GetService(typeof(INameDirectory))!;
        return await directory.IsTakenAsync(value as string ?? "", cancellationToken)
            ? new ValidationResult("This name is taken", [context.MemberName!])
            : ValidationResult.Success;
    }

    // The synchronous path must not silently accept the value.
    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        throw new NotSupportedException("Use asynchronous validation.");
}

public sealed class SignUpModel
{
    [Required, FreeName]
    public string UserName { get; set; } = "";
}
