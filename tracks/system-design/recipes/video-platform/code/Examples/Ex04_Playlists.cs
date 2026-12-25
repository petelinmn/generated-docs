// Example: building HLS playlists for the ready qualities of a video.
//
// Module: system-design/recipes/video-platform (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Playlist"
using System.Globalization;
using System.Text;

namespace Video.Examples;

#region playlists
public sealed record Variant(string Name, int PeakBitsPerSecond, int Width, int Height);

public static class HlsPlaylists
{
    // The entry point of the player: one line per quality.
    public static string Master(IEnumerable<Variant> variants)
    {
        var text = new StringBuilder("#EXTM3U\n");
        foreach (var v in variants.OrderBy(v => v.PeakBitsPerSecond))
            text.Append(CultureInfo.InvariantCulture,
                    $"#EXT-X-STREAM-INF:BANDWIDTH={v.PeakBitsPerSecond},RESOLUTION={v.Width}x{v.Height}\n")
                .Append($"{v.Name}/index.m3u8\n");
        return text.ToString();
    }

    // The segments of one quality. ENDLIST says that no more will appear.
    public static string Media(IReadOnlyList<double> segmentSeconds)
    {
        var text = new StringBuilder("#EXTM3U\n#EXT-X-VERSION:3\n#EXT-X-PLAYLIST-TYPE:VOD\n");
        text.Append(CultureInfo.InvariantCulture,
            $"#EXT-X-TARGETDURATION:{(int)Math.Ceiling(segmentSeconds.Max())}\n");
        for (var i = 0; i < segmentSeconds.Count; i++)
            text.Append(CultureInfo.InvariantCulture, $"#EXTINF:{segmentSeconds[i]:0.000},\n{i}.ts\n");
        return text.Append("#EXT-X-ENDLIST\n").ToString();
    }
}
#endregion
