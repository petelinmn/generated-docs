using Video.Examples;
using Video.Solutions;

namespace Video.Tests;

public class PipelineTests
{
    [Fact]
    public void A_quality_is_playable_when_all_its_segments_are_done()
    {
        var plan = new TranscodingPlan("v", 2, "360p", "1080p");
        Assert.Equal(4, plan.Remaining);

        plan.Complete(new("v", 0, "360p"));
        Assert.Empty(plan.Playable());
        plan.Complete(new("v", 1, "360p"));

        Assert.Equal(["360p"], plan.Playable());
    }

    [Fact]
    public void A_redelivered_job_is_ignored()
    {
        var plan = new TranscodingPlan("v", 1, "360p");

        Assert.True(plan.Complete(new("v", 0, "360p")));
        Assert.False(plan.Complete(new("v", 0, "360p")));
        Assert.Equal(0, plan.Remaining);
    }
}

public class AdaptiveTests
{
    private static readonly Rendition[] Ladder = [new("1080p", 5_000), new("360p", 800), new("720p", 2_500)];

    [Theory]
    [InlineData(10_000, 20, "1080p")]
    [InlineData(4_000, 20, "720p")]
    [InlineData(500, 20, "360p")]
    [InlineData(10_000, 1, "360p")]
    public void Quality_follows_throughput_and_buffer(int kbps, int bufferedSeconds, string expected) =>
        Assert.Equal(expected, Player.Choose(Ladder, kbps, TimeSpan.FromSeconds(bufferedSeconds)).Name);
}

public class ViewCounterTests
{
    [Fact]
    public async Task No_view_is_lost_while_draining()
    {
        var counter = new ViewCounter();
        long total = 0;
        var writers = Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() =>
        {
            for (var i = 0; i < 5_000; i++) counter.View("v");
        }, TestContext.Current.CancellationToken)));

        while (!writers.IsCompleted) total += counter.Drain().GetValueOrDefault("v");
        await writers;
        total += counter.Drain().GetValueOrDefault("v");

        Assert.Equal(40_000, total);
    }
}

public class SolutionsTests
{
    [Fact]
    public void Egress() => Assert.Equal(15, Exercises.EgressTbps(5_000_000, 3_000), 3);

    [Fact]
    public void Playlist_lists_every_segment_and_ends()
    {
        var lines = Exercises.Playlist(2, 6).Split('\n');

        Assert.Equal("#EXTM3U", lines[0]);
        Assert.Equal(2, lines.Count(l => l.EndsWith(".ts")));
        Assert.Equal("#EXT-X-ENDLIST", lines[^1]);
    }

    [Fact]
    public void Origin_traffic() => Assert.Equal(0.75, Exercises.OriginTbps(15, 0.95), 3);
}

public class PlaylistTests
{
    [Fact]
    public void The_master_playlist_lists_qualities_from_the_lightest()
    {
        var master = HlsPlaylists.Master(
            [new("1080p", 5_000_000, 1920, 1080), new("360p", 800_000, 640, 360)]);

        Assert.Equal(
            "#EXTM3U\n" +
            "#EXT-X-STREAM-INF:BANDWIDTH=800000,RESOLUTION=640x360\n360p/index.m3u8\n" +
            "#EXT-X-STREAM-INF:BANDWIDTH=5000000,RESOLUTION=1920x1080\n1080p/index.m3u8\n",
            master);
    }

    [Fact]
    public void The_media_playlist_is_closed_and_uses_a_decimal_point()
    {
        var media = HlsPlaylists.Media([6, 2.5]);

        Assert.Contains("#EXT-X-TARGETDURATION:6\n", media);
        Assert.Contains("#EXTINF:2.500,\n1.ts\n", media);
        Assert.EndsWith("#EXT-X-ENDLIST\n", media);
    }
}
