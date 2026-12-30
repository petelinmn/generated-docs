using Examples;
using Solutions;

namespace Tests;

// Exact byte counts depend on the runtime and on JIT optimizations, so the tests compare approaches.
public class SolutionsTests
{
    private static long Alloc(Action a) => Allocations.Measure(a);

    [Fact]
    public void S01_concat_is_cheapest_and_plus_is_worst()
    {
        Assert.Equal(Exercises.JoinWithPlus(), Exercises.JoinWithConcat());
        Assert.Equal(Exercises.JoinWithPlus(), Exercises.JoinWithBuilder());

        var plus = Alloc(() => Exercises.JoinWithPlus());
        var builder = Alloc(() => Exercises.JoinWithBuilder());
        var concat = Alloc(() => Exercises.JoinWithConcat());

        Assert.True(concat < builder && builder < plus, $"concat={concat} builder={builder} plus={plus}");
    }

    [Fact]
    public void S02_loop_does_not_allocate()
    {
        Assert.Equal(Exercises.SumWithLinq(), Exercises.SumWithLoop());
        Assert.Equal(0, Alloc(() => Exercises.SumWithLoop()));
        Assert.True(Alloc(() => Exercises.SumWithLinq()) > 0);
    }

    [Fact]
    public void S03_span_params_do_not_allocate()
    {
        Assert.Equal(Exercises.PassAsObjects(), Exercises.PassAsSpan());
        Assert.Equal(0, Alloc(() => Exercises.PassAsSpan()));
    }

    [Fact]
    public void S04_struct_enumerator_is_not_boxed()
    {
        Assert.Equal(Exercises.SumList(), Exercises.SumEnumerable());
        Assert.Equal(0, Alloc(() => Exercises.SumList()));
    }
}
