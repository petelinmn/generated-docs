// Fixed version of task 10. Tests: dotnet test --filter "FullyQualifiedName~QueueTests"
using System.Threading.Channels;

namespace Shop.Email.Fixed;

public sealed record EmailMessage(string To, string Subject);

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct);
}

public sealed class EmailQueue(IEmailSender sender)
{
    private readonly Channel<EmailMessage> _channel =
        Channel.CreateBounded<EmailMessage>(new BoundedChannelOptions(100));

    private Task _worker = Task.CompletedTask;

    public int FailedCount { get; private set; }

    // Waits while the queue is full and throws ChannelClosedException after StopAsync.
    public ValueTask EnqueueAsync(EmailMessage message, CancellationToken ct = default) =>
        _channel.Writer.WriteAsync(message, ct);

    // Task.Run unwraps the inner task, so _worker completes when the loop does.
    public void Start(CancellationToken stopping = default) =>
        _worker = Task.Run(() => ProcessAsync(stopping));

    public async Task StopAsync(CancellationToken ct = default)
    {
        _channel.Writer.TryComplete();
        await _worker.WaitAsync(ct);
    }

    private async Task ProcessAsync(CancellationToken ct)
    {
        await foreach (var message in _channel.Reader.ReadAllAsync(ct))
        {
            try
            {
                await sender.SendAsync(message, ct);
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                // One bad message must not stop the queue. A real service also logs the exception.
                FailedCount++;
            }
        }
    }
}
