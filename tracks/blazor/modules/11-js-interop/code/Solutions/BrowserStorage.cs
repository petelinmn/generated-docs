// Solution: exercise 1 - localStorage behind a typed service.
// Module: blazor/11-js-interop (exercises)
using System.Text.Json;
using Microsoft.JSInterop;

namespace Solutions;

public sealed class BrowserStorage(IJSRuntime js)
{
    public ValueTask SetAsync<T>(string key, T value) =>
        js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value));

    public async ValueTask<T?> GetAsync<T>(string key)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
