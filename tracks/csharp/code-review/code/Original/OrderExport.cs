namespace Shop.Export;

public sealed record OrderRow(int Id, string Customer, decimal Total);

public interface IOrderSource
{
    Task<IReadOnlyList<OrderRow>> LoadAsync(CancellationToken ct);
}

public sealed class OrderExporter(IOrderSource source, string directory)
{
    public async Task<string> ExportAsync(string fileName, CancellationToken ct = default)
    {
        var path = Path.Combine(directory, fileName);
        var writer = new StreamWriter(path);

        await writer.WriteLineAsync("id;customer;total");

        var orders = source.LoadAsync(ct).Result;

        foreach (var order in orders)
        {
            await writer.WriteLineAsync($"{order.Id};{order.Customer};{order.Total}");
        }

        return path;
    }
}
