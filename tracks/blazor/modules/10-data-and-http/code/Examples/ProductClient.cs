// Example: a typed HttpClient behind an interface.
// Module: blazor/10-data-and-http (basics)
using System.Net;
using System.Net.Http.Json;

namespace Examples;

public sealed record Product(int Id, string Name);

public interface IProductSource
{
    Task<Product[]> ListAsync(string search, CancellationToken cancellationToken);

    Task<Product?> FindAsync(int id, CancellationToken cancellationToken);
}

public sealed class ProductClient(HttpClient http) : IProductSource
{
    public async Task<Product[]> ListAsync(string search, CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<Product[]>(
            $"api/products?search={Uri.EscapeDataString(search)}", cancellationToken) ?? [];

    public async Task<Product?> FindAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync($"api/products/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;                        // "no such record" is not an error
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>(cancellationToken);
    }
}
