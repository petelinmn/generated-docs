// Example: a geohash, which turns two coordinates into one sortable string.
//
// Module: system-design/recipes/ride-hailing (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Geohash"
namespace Rides.Examples;

#region geohash
public static class Geohash
{
    private const string Alphabet = "0123456789bcdefghjkmnpqrstuvwxyz";

    public static string Encode(double latitude, double longitude, int length)
    {
        double south = -90, north = 90, west = -180, east = 180;
        var result = new char[length];
        var longitudeTurn = true;

        for (var i = 0; i < length; i++)
        {
            var index = 0;
            for (var bit = 0; bit < 5; bit++)           // 5 bits per character
            {
                // Halve the longitude and latitude ranges in turn.
                if (longitudeTurn) index = index * 2 + Halve(longitude, ref west, ref east);
                else index = index * 2 + Halve(latitude, ref south, ref north);
                longitudeTurn = !longitudeTurn;
            }
            result[i] = Alphabet[index];
        }
        return new string(result);
    }

    private static int Halve(double value, ref double low, ref double high)
    {
        var middle = (low + high) / 2;
        if (value >= middle) { low = middle; return 1; }
        high = middle;
        return 0;
    }
}
#endregion
