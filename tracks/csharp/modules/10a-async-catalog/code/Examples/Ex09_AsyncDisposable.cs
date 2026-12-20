// Example: IAsyncDisposable — await using, disposal order, the dual Dispose pattern.
// Module: csharp/10a-async-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~AsyncDisposable"
namespace Examples;

#region async-disposable
public sealed class Connection(string name, List<string> log) : IAsyncDisposable, IDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Yield();                    // flush buffers, send "goodbye"
        log.Add($"{name}: async dispose");
    }

    public void Dispose() => log.Add($"{name}: sync dispose");
}
#endregion

public static class AsyncDisposal
{
    #region await-using
    public static async Task<List<string>> Order()
    {
        var log = new List<string>();
        await using (var a = new Connection("a", log))
        await using (var b = new Connection("b", log))
        {
            log.Add("work");
        }                                      // disposed in reverse order: b, then a
        using (var c = new Connection("c", log)) { }   // plain using calls Dispose()
        return log;
    }
    #endregion
}
