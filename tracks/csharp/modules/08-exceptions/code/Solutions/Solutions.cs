// Solutions to the exercises of module csharp/08-exceptions.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

// Exercise 1: a custom exception with data and an inner exception.
public class InsufficientFundsException : Exception
{
    public decimal Shortfall { get; }

    public InsufficientFundsException(decimal shortfall)
        : base($"Short by {shortfall}.") => Shortfall = shortfall;

    public InsufficientFundsException(decimal shortfall, Exception inner)
        : base($"Short by {shortfall}.", inner) => Shortfall = shortfall;
}

public class Account(decimal balance)
{
    public decimal Balance => balance;

    public void Withdraw(decimal amount)
    {
        if (amount > balance) throw new InsufficientFundsException(amount - balance);
        balance -= amount;
    }
}

public static class Exercises
{
    // Exercise 2: finally runs on both the normal and the exceptional path.
    public static string Divide(int a, int b, List<string> log)
    {
        try { log.Add("try"); return (a / b).ToString(); }
        catch (DivideByZeroException) { log.Add("catch"); return "error"; }
        finally { log.Add("finally"); }
    }

    // Exercise 4: exception filters decide which errors are retried.
    public static T Retry<T>(Func<T> op, int max)
    {
        for (int i = 1; ; i++)
        {
            try { return op(); }
            catch (Exception e) when (e is TimeoutException && i < max) { }
        }
    }

    // Exercise 5: cleanup errors must not mask the original exception.
    public static void Bad()
    {
        try { throw new Exception("original"); }
        finally { throw new Exception("cleanup failed"); }
    }

    public static void Good()
    {
        try { throw new Exception("original"); }
        finally
        {
            try { throw new Exception("cleanup failed"); }
            catch (Exception) { /* log it, never mask the original */ }
        }
    }
}
