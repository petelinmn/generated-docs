using Examples;

namespace Tests;

public class SpanTests
{
    [Fact]
    public void Slice_writes_into_the_array() => Assert.Equal([1, 99, 3, 4, 5, 6], Spans.WriteThroughSlice());

    [Fact]
    public void Parsing_over_slices() => Assert.Equal(67, Spans.SumSemicolons("42;17;8"));

    [Fact]
    public void Stack_buffer() => Assert.Equal((16, 7), Spans.Stack());
}

public class MemoryTests
{
    [Fact]
    public async Task Memory_survives_an_await()
    {
        var array = new byte[8];
        Assert.Equal(4, await Memories.ReadAsync(array.AsMemory(2, 4)));
        Assert.Equal([0, 0, 1, 1, 1, 1, 0, 0], array);
    }
}
