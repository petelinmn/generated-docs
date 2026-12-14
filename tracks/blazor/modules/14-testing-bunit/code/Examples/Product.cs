// Example: the service a component depends on.
// Module: blazor/14-testing-bunit (advanced)
namespace Examples;

public record Product(int Id, string Name);

public interface IProductApi
{
    Task<IReadOnlyList<Product>> GetAsync(CancellationToken cancellationToken = default);
}
