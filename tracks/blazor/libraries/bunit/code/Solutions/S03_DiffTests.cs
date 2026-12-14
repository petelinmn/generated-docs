// Solution: exercise 3 - ignore an attribute that changes between runs.
// Module: blazor/libraries/bunit (exercises)

namespace Solutions;

public sealed class S03_DiffTests : BunitContext
{
    [Fact]
    public void A_generated_id_does_not_break_the_comparison()
    {
        var cut = Render<Badge>();

        cut.MarkupMatches("""<span id:ignore class="badge">new</span>""");
    }
}
