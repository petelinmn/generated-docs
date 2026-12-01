// Solutions to the video platform exercises.
//
// Module: system-design/recipes/video-platform (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
namespace Video.Solutions;

public static class Exercises
{
    #region egress
    // Exercise 1: outgoing traffic in terabits per second.
    public static double EgressTbps(long concurrentViewers, int averageKbps) =>
        concurrentViewers * averageKbps * 1_000.0 / 1e12;
    #endregion

    #region playlist
    // Exercise 2: a minimal HLS media playlist for a finished video.
    public static string Playlist(int segments, int seconds)
    {
        var lines = new List<string>
        {
            "#EXTM3U", "#EXT-X-VERSION:3", $"#EXT-X-TARGETDURATION:{seconds}", "#EXT-X-MEDIA-SEQUENCE:0",
        };
        for (var i = 0; i < segments; i++)
        {
            lines.Add($"#EXTINF:{seconds}.0,");
            lines.Add($"segment{i}.ts");
        }
        lines.Add("#EXT-X-ENDLIST");
        return string.Join('\n', lines);
    }
    #endregion

    #region hit
    // Exercise 3: how much traffic still reaches the origin behind a CDN.
    public static double OriginTbps(double totalTbps, double cacheHitRatio) => totalTbps * (1 - cacheHitRatio);
    #endregion
}
