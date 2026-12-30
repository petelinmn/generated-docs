// Example: choosing a Russian plural form; .NET has no built-in plural rules.
// Module: csharp/09b-globalization-and-localization (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Plurals"
namespace Examples;

#region plurals
public static class Plurals
{
    public static string Russian(int n, string one, string few, string many)
    {
        var mod100 = Math.Abs(n % 100);
        var mod10 = mod100 % 10;
        if (mod100 is >= 11 and <= 14) return many;
        return mod10 switch
        {
            1 => one,
            >= 2 and <= 4 => few,
            _ => many,
        };
    }
}
#endregion
