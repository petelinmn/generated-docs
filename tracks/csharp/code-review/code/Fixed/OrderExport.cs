// Fixed version of task 07. Tests: dotnet test --filter "FullyQualifiedName~ExportTests"
using System.Globalization;

namespace Shop.Export.Fixed;

public sealed record OrderRow(int Id, string Customer, decimal Total);

public interface IOrderSource
{
    Task<IReadOnlyList<OrderRow>> LoadAsync(CancellationToken ct);
}

public sealed class OrderExporter(IOrderSource source, string directory)
{
    public async Task<string> ExportAsync(string fileName, CancellationToken ct = default)
    {
        // A name with directory parts would let the caller write anywhere on the disk.
        if (fileName != Path.GetFileName(fileName) || fileName is "" or "." or "..")
        {
            throw new ArgumentException("A plain file name is expected", nameof(fileName));
        }

        var orders = await source.LoadAsync(ct);

        var path = Path.Combine(directory, fileName);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            await using (var writer = new StreamWriter(temporary))
            {
                await writer.WriteLineAsync("id;customer;total");

                foreach (var order in orders)
                {
                    var total = order.Total.ToString(CultureInfo.InvariantCulture);
                    await writer.WriteLineAsync($"{order.Id};{Escape(order.Customer)};{total}".AsMemory(), ct);
                }
            }

            // The reader sees either the old file or the complete new one.
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }

        return path;
    }

    private static string Escape(string value) =>
        value.AsSpan().IndexOfAny(";\"\r\n") < 0 ? value : $"\"{value.Replace("\"", "\"\"")}\"";
}
