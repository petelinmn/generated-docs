using Examples;

namespace Tests;

public class AllocationTests
{
    [Fact]
    public void Nothing_allocated_by_arithmetic()
    {
        var x = 0;
        Assert.Equal(0, Allocations.Measure(() => x++));
    }

    [Fact]
    public void An_array_costs_at_least_its_length()
    {
        byte[]? keep = null;
        Assert.InRange(Allocations.Measure(() => keep = new byte[4096]), 4096, 4200);
        GC.KeepAlive(keep);
    }
}

public class BufferTests
{
    [Fact]
    public void All_strategies_give_a_large_enough_buffer()
    {
        var buffers = new Buffers();
        Assert.Equal(4096, buffers.NewArray());
        Assert.True(buffers.Pooled() >= 4096);      // the pool may hand out a bigger array
        Assert.Equal(4096, buffers.StackAlloc());
    }

    [Fact]
    public void Pooled_and_stack_buffers_do_not_allocate()
    {
        var buffers = new Buffers();
        Assert.True(Allocations.Measure(() => buffers.NewArray()) >= 4096);
        Assert.Equal(0, Allocations.Measure(() => buffers.Pooled()));
        Assert.Equal(0, Allocations.Measure(() => buffers.StackAlloc()));
    }
}
