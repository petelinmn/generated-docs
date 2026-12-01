// Example: the player chooses a quality from the measured throughput.
//
// Module: system-design/recipes/video-platform (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Adaptive"
namespace Video.Examples;

public sealed record Rendition(string Name, int Kbps);

#region adaptive
public static class Player
{
    // Keep a safety margin; with a nearly empty buffer take the lowest quality.
    public static Rendition Choose(
        IReadOnlyList<Rendition> ladder, double measuredKbps, TimeSpan buffered, double margin = 0.8)
    {
        var byRate = ladder.OrderBy(r => r.Kbps).ToList();
        if (buffered < TimeSpan.FromSeconds(4)) return byRate[0];
        return byRate.LastOrDefault(r => r.Kbps <= measuredKbps * margin) ?? byRate[0];
    }
}
#endregion
