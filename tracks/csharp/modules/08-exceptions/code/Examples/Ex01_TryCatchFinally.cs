// Example: execution order of try/catch/finally and picking the most specific handler.
// Module: csharp/08-exceptions (basics)
// Tests: dotnet test --filter "FullyQualifiedName~TryCatchFinally"
namespace Examples;

public static class TryCatchFinally
{
    public static List<string> Run(bool fail)
    {
        var log = new List<string>();
        try
        {
            log.Add("try");
            if (fail) throw new InvalidOperationException("boom");
        }
        catch (InvalidOperationException ex)
        {
            log.Add($"catch: {ex.Message}");
        }
        finally
        {
            log.Add("finally");
        }
        return log;
    }

    // Handlers are checked top to bottom, so the derived type must come first.
    public static string Handler(Exception error)
    {
        try { throw error; }
        catch (ArgumentNullException) { return "specific"; }
        catch (ArgumentException) { return "general"; }
    }
}
