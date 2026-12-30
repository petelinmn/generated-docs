// Example: a class hides its state and changes it only through methods.
// Module: csharp/04-oop-basics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~AccountTests"
namespace Examples;

public class Account
{
    private decimal _balance;               // field: the object's state, hidden from outside

    public string Owner { get; }            // property: controlled access

    public Account(string owner, decimal initial)   // constructor: runs on `new`
    {
        Owner = owner;
        _balance = initial;
    }

    public decimal Balance => _balance;     // read-only property

    public void Deposit(decimal amount)     // method: behavior
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }
}
