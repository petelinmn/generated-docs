// Example: planned JavaScript calls.
// Module: blazor/14-testing-bunit (advanced)

namespace Examples;

public sealed class Ex03_JsInteropTests : BunitContext
{
    [Fact]
    public void Copies_through_the_module()
    {
        var module = JSInterop.SetupModule("./clipboard.js");
        module.Setup<bool>("copy", "https://example.com").SetResult(true);

        var cut = Render<CopyLink>(p => p.Add(c => c.Url, "https://example.com"));
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Equal("Copied", cut.Find("button").TextContent));
        module.VerifyInvoke("copy");
    }
}
