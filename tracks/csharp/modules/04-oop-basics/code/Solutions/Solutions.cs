// Solutions to the exercises of module csharp/04-oop-basics.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

// Exercise 1: encapsulation — the balance changes only through validated methods.
public class BankAccount
{
    private decimal _balance;
    public string Owner { get; }
    public decimal Balance => _balance;

    public BankAccount(string owner, decimal initial)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        ArgumentOutOfRangeException.ThrowIfNegative(initial);
        Owner = owner;
        _balance = initial;
    }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > _balance) throw new InvalidOperationException("Insufficient funds.");
        _balance -= amount;
    }
}

// Exercise 2: an abstract base class and polymorphic calls.
public abstract class Shape
{
    public abstract double Area();
    public override string ToString() => FormattableString.Invariant($"{GetType().Name} area={Area():F2}");
}

public class Circle(double r) : Shape { public override double Area() => Math.PI * r * r; }
public class Rectangle(double w, double h) : Shape { public override double Area() => w * h; }

// Exercise 3: the order of initialization in an inheritance chain.
public static class Trace
{
    public static readonly List<string> Log = new();
    public static int Add(string m) { Log.Add(m); return 0; }
}

#pragma warning disable CS0414, IDE0052 // the fields exist only to record the initialization order
public class Base
{
    private readonly int _f = Trace.Add("base field");
    public Base() { Trace.Add("base ctor"); }
}

public class Derived : Base
{
    private readonly int _g = Trace.Add("derived field");
    public Derived() { Trace.Add("derived ctor"); }
}
#pragma warning restore CS0414, IDE0052

// Exercise 4: replace member hiding with real overriding.
public class Animal { public virtual string Kind() => "Animal"; }
public class Dog : Animal { public override string Kind() => "Dog"; }

// Exercise 5: value equality for a class.
public sealed class Money : IEquatable<Money>
{
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }

    public bool Equals(Money? o) => o is not null && Amount == o.Amount && Currency == o.Currency;
    public override bool Equals(object? o) => Equals(o as Money);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
    public static bool operator ==(Money? a, Money? b) => a is null ? b is null : a.Equals(b);
    public static bool operator !=(Money? a, Money? b) => !(a == b);
    public override string ToString() => $"{Amount} {Currency}";
}
