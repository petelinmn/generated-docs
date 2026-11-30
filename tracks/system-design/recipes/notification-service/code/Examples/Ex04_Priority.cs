// Example: separate queues keep a marketing campaign from delaying login codes.
//
// Module: system-design/recipes/notification-service (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Priority"
namespace Notify.Examples;

#region priority
public sealed class PriorityQueues(int transactionalShare = 4)
{
    private readonly Queue<Notification> _transactional = new();
    private readonly Queue<Notification> _marketing = new();
    private int _streak;

    public void Add(Notification n) =>
        (n.Priority == Priority.Transactional ? _transactional : _marketing).Enqueue(n);

    // Urgent first, but every few urgent messages one ordinary message goes through,
    // so the ordinary queue is never starved.
    public bool TryTake(out Notification? next)
    {
        var turnForMarketing = _streak >= transactionalShare && _marketing.Count > 0;
        if (!turnForMarketing && _transactional.TryDequeue(out next))
        {
            _streak++;
            return true;
        }
        _streak = 0;
        return _marketing.TryDequeue(out next) || _transactional.TryDequeue(out next);
    }
}
#endregion
