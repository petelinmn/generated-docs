// Solutions to the ticket booking exercises.
//
// Module: system-design/recipes/ticket-booking (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
namespace Booking.Solutions;

public static class Exercises
{
    #region adjacent
    // Exercise 1: the first block of adjacent free seats in a row (true = free).
    public static int FindAdjacent(IReadOnlyList<bool> row, int count)
    {
        var run = 0;
        for (var i = 0; i < row.Count; i++)
        {
            run = row[i] ? run + 1 : 0;
            if (run == count) return i - count + 1;
        }
        return -1;
    }
    #endregion

    #region admission
    // Exercise 2: how many buyers to admit per second so the booking service is not overloaded.
    public static int AdmissionPerSecond(int serviceRequestsPerSecond, int requestsPerBuyer) =>
        serviceRequestsPerSecond / requestsPerBuyer;
    #endregion

    #region order
    // Exercise 3: lock rows in one global order, so two buyers cannot deadlock each other.
    public static IReadOnlyList<string> LockOrder(IEnumerable<string> seats) =>
        seats.Distinct().Order(StringComparer.Ordinal).ToList();
    #endregion
}
