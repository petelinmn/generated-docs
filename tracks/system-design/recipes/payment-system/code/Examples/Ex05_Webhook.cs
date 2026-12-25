// Example: checking that a notification really came from the provider and is recent.
//
// Module: system-design/recipes/payment-system (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Webhook"
using System.Security.Cryptography;
using System.Text;

namespace Payments.Examples;

#region webhook
public static class WebhookSignature
{
    public static string Sign(byte[] secret, long unixSeconds, string body) =>
        Convert.ToHexStringLower(
            HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes($"{unixSeconds}.{body}")));

    // The body must be the raw text as received: parsing and re-serialising changes the bytes.
    public static bool IsValid(
        byte[] secret, long unixSeconds, string body, string signature,
        DateTimeOffset now, TimeSpan tolerance)
    {
        // The timestamp is signed, so an old message cannot be given a new one.
        if ((now - DateTimeOffset.FromUnixTimeSeconds(unixSeconds)).Duration() > tolerance) return false;

        // Constant time: the comparison must not reveal how many characters matched.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Sign(secret, unixSeconds, body)),
            Encoding.ASCII.GetBytes(signature));
    }
}
#endregion
