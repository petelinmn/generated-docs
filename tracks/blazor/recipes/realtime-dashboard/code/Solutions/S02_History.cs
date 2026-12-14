// Solution: the last N items, safe for one writer and many readers.
// Module: blazor/recipes/realtime-dashboard (exercise 2)
namespace Solutions;

public sealed class S02_History<T>(int capacity)
{
    private readonly Queue<T> items = new(capacity);
    private readonly Lock gate = new();

    public void Add(T item)
    {
        lock (gate)
        {
            if (items.Count == capacity)
            {
                items.Dequeue();
            }

            items.Enqueue(item);
        }
    }

    // A copy: the caller can enumerate it while new items arrive.
    public T[] Snapshot()
    {
        lock (gate)
        {
            return [.. items];
        }
    }
}
