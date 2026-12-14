// Example: authorization test double and component stubs.
// Module: blazor/14-testing-bunit (advanced)
using Bunit.TestDoubles;

namespace Examples;

public sealed class Ex04_DoublesTests : BunitContext
{
    [Fact]
    public void An_admin_sees_the_button()
    {
        var auth = AddAuthorization();
        auth.SetAuthorized("alice");
        auth.SetRoles("admin");

        var cut = RenderPanel();

        cut.Find("button");
    }

    [Fact]
    public void A_guest_sees_text_only()
    {
        AddAuthorization();

        var cut = RenderPanel();

        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void The_chart_is_replaced_by_a_stub()
    {
        ComponentFactories.AddStub<Chart>();

        var cut = Render<Dashboard>();

        var chart = cut.FindComponent<Stub<Chart>>();
        Assert.Equal("Revenue", chart.Instance.Parameters.Get(c => c.Title));
    }

    private IRenderedComponent<AdminPanel> RenderPanel() => Render<AdminPanel>();
}
