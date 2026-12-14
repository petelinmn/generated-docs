using System.Threading.Channels;

namespace Shop.Email;

public sealed record EmailMessage(string To, string Subject);

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct);
}

public sealed class EmailQueue(IEmailSender sender)
{
    private readonly Channel<EmailMessage> _channel =
        Channel.CreateBounded<EmailMessage>(new BoundedChannelOptions(100));

    private Task? _worker;

    public int FailedCount { get; private set; }

    public void Enqueue(EmailMessage message) => _channel.Writer.TryWrite(message);

    public void Start(CancellationToken stopping = default)
    {
        _worker = Task.Factory.StartNew(
            async () => await ProcessAsync(stopping),
            TaskCreationOptions.LongRunning);
    }

    public async Task StopAsync(CancellationToken ct = default)
    {
        _channel.Writer.Complete();
        await _worker!;
    }

    private async Task ProcessAsync(CancellationToken ct)
    {
        await foreach (var message in _channel.Reader.ReadAllAsync(ct))
        {
            await sender.SendAsync(message, ct);
        }
    }
}
