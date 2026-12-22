namespace Examples;

#region custom-types
// A base type per area lets callers catch "anything from billing" without catching everything.
public abstract class BillingException : Exception
{
    protected BillingException(string message, Exception? inner = null) : base(message, inner) { }
}

public sealed class InsufficientFundsException(decimal balance, decimal required)
    : BillingException($"Balance {balance:0.00} is below the required {required:0.00}.")
{
    public decimal Balance { get; } = balance;
    public decimal Required { get; } = required;
    public decimal Missing => Required - Balance;
}

// Derive from the closest standard type when the meaning is the same: callers already handle it.
public sealed class InvalidIbanException(string value, string? paramName = null)
    : ArgumentException($"'{value}' is not a valid IBAN.", paramName);
#endregion

public static class Custom
{
    #region custom-usage
    public static (string, decimal, bool, string) Usage()
    {
        try { throw new InsufficientFundsException(10m, 25.5m); }
        catch (BillingException e) when (e is InsufficientFundsException f)
        {
            return (f.Message, f.Missing, e is Exception, e.GetType().BaseType!.Name);
        }
    }

    public static (string, string) StandardBase()
    {
        try { throw new InvalidIbanException("XX00", "iban"); }
        catch (ArgumentException e) { return (e.ParamName!, e.Message.Split('\n')[0]); }   // caught as the standard type
    }
    #endregion

    #region data
    // Data carries context without a new type; keys should be strings or serializable values.
    public static (object?, int) DataBag()
    {
        try
        {
            try { throw new InvalidOperationException("db"); }
            catch (Exception e) { e.Data["orderId"] = 17; e.Data["attempt"] = 2; throw; }
        }
        catch (Exception e) { return (e.Data["orderId"], e.Data.Count); }
    }
    #endregion
}
