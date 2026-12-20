// Example: generic math with INumber<T> and static abstract members.
// Module: csharp/02b-numeric-types-and-math (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~GenericMath"
using System.Numerics;

namespace Examples;

public static class GenericMath
{
    #region sum
    public static T Sum<T>(ReadOnlySpan<T> values) where T : INumber<T>
    {
        var sum = T.Zero;
        foreach (var value in values) sum += value;
        return sum;
    }

    public static double Mean<T>(ReadOnlySpan<T> values) where T : INumber<T> =>
        double.CreateChecked(Sum(values)) / values.Length;
    #endregion

    #region create
    public static (byte Saturating, byte Truncating, string Checked) Create(int value)
    {
        string checkedResult;
        try { checkedResult = byte.CreateChecked(value).ToString(); }
        catch (OverflowException) { checkedResult = "overflow"; }
        return (byte.CreateSaturating(value), byte.CreateTruncating(value), checkedResult);
    }
    #endregion

    #region custom
    public readonly record struct Meters(double Value) :
        IAdditionOperators<Meters, Meters, Meters>,
        IAdditiveIdentity<Meters, Meters>
    {
        public static Meters AdditiveIdentity => new(0);
        public static Meters operator +(Meters a, Meters b) => new(a.Value + b.Value);
    }

    public static T Total<T>(ReadOnlySpan<T> values)
        where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        var sum = T.AdditiveIdentity;
        foreach (var value in values) sum += value;
        return sum;
    }
    #endregion

    #region checked-operator
    public readonly record struct Cents(int Value)
    {
        public static Cents operator +(Cents a, Cents b) => new(a.Value + b.Value);
        public static Cents operator checked +(Cents a, Cents b) => new(checked(a.Value + b.Value));
    }
    #endregion
}
