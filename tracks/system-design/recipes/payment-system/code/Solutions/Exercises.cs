// Solutions to the payment system exercises.
//
// Module: system-design/recipes/payment-system (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Security.Cryptography;
using System.Text;

namespace Payments.Solutions;

public static class Exercises
{
    #region split
    // Exercise 1: split an amount into shares without losing or inventing a cent.
    public static long[] Split(long amountCents, int parts)
    {
        var share = amountCents / parts;
        var rest = amountCents % parts;
        return Enumerable.Range(0, parts).Select(i => share + (i < rest ? 1 : 0)).ToArray();
    }
    #endregion

    #region refund
    // Exercise 2: partial refunds must never exceed what was paid.
    public static bool CanRefund(long paidCents, IEnumerable<long> refundedCents, long requestedCents) =>
        requestedCents > 0 && refundedCents.Sum() + requestedCents <= paidCents;
    #endregion

    #region webhook
    // Exercise 3: accept a notification only if it was signed with the shared secret.
    public static string Sign(byte[] secret, string body) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes(body)));

    public static bool IsGenuine(byte[] secret, string body, string signature) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Sign(secret, body)), Encoding.ASCII.GetBytes(signature));
    #endregion
}
