// Example: transcoding jobs per segment and per quality, safe to repeat.
//
// Module: system-design/recipes/video-platform (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Pipeline"
namespace Video.Examples;

public sealed record Job(string VideoId, int Segment, string Quality);

#region pipeline
public sealed class TranscodingPlan
{
    private readonly Lock _gate = new();
    private readonly HashSet<Job> _pending;
    private readonly HashSet<string> _qualities;
    private readonly int _segments;

    public TranscodingPlan(string videoId, int segments, params string[] qualities)
    {
        _segments = segments;
        _qualities = [.. qualities];
        _pending = (from s in Enumerable.Range(0, segments)
                    from q in qualities
                    select new Job(videoId, s, q)).ToHashSet();
    }

    public int Remaining
    {
        get { lock (_gate) return _pending.Count; }
    }

    // A queue may deliver a job twice: completing it again changes nothing.
    public bool Complete(Job job)
    {
        lock (_gate) return _pending.Remove(job);
    }

    // A quality can be published as soon as all of its segments are ready.
    public IReadOnlyList<string> Playable()
    {
        lock (_gate)
            return _qualities.Where(q => !_pending.Any(j => j.Quality == q)).Order().ToList();
    }

    public int Segments => _segments;
}
#endregion
