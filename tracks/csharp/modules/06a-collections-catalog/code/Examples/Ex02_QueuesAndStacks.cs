// Example: Queue<T>, Stack<T>, PriorityQueue<TElement, TPriority>.
// Module: csharp/06a-collections-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~QueuesAndStacks"
namespace Examples;

public static class QueuesAndStacks
{
    #region bfs
    // Queue<T> gives breadth-first order: the shortest path in steps on an unweighted graph.
    public static int Steps(Dictionary<string, string[]> graph, string from, string to)
    {
        var queue = new Queue<(string Node, int Depth)>();
        var seen = new HashSet<string> { from };
        queue.Enqueue((from, 0));
        while (queue.TryDequeue(out var current))
        {
            if (current.Node == to) return current.Depth;
            foreach (var next in graph.GetValueOrDefault(current.Node, []))
                if (seen.Add(next)) queue.Enqueue((next, current.Depth + 1));
        }
        return -1;
    }
    #endregion

    #region brackets
    // Stack<T>: the last opened bracket must be closed first.
    public static bool Balanced(string text)
    {
        var stack = new Stack<char>();
        foreach (var c in text)
        {
            switch (c)
            {
                case '(' or '[' or '{': stack.Push(c); break;
                case ')' when !stack.TryPop(out var o) || o != '(': return false;
                case ']' when !stack.TryPop(out var o) || o != '[': return false;
                case '}' when !stack.TryPop(out var o) || o != '{': return false;
            }
        }
        return stack.Count == 0;
    }
    #endregion

    #region priority
    // PriorityQueue is a min-heap: Dequeue returns the smallest priority first.
    public static List<string> ByPriority(IEnumerable<(string Task, int Priority)> tasks)
    {
        var queue = new PriorityQueue<string, int>(tasks);
        var order = new List<string>();
        while (queue.TryDequeue(out var task, out _)) order.Add(task);
        return order;
    }

    // Max-heap: invert the comparer.
    public static List<int> Descending(IEnumerable<int> values)
    {
        var queue = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        foreach (var v in values) queue.Enqueue(v, v);
        var result = new List<int>();
        while (queue.Count > 0) result.Add(queue.Dequeue());
        return result;
    }
    #endregion

    #region dijkstra
    // Dijkstra with PriorityQueue: no "decrease key", so stale entries are skipped.
    public static Dictionary<string, int> ShortestDistances(
        Dictionary<string, (string To, int Weight)[]> graph, string start)
    {
        var dist = new Dictionary<string, int> { [start] = 0 };
        var queue = new PriorityQueue<string, int>();
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out var node, out var d))
        {
            if (d > dist[node]) continue; // a stale entry: a shorter path was found later
            foreach (var (to, w) in graph.GetValueOrDefault(node, []))
            {
                var nd = d + w;
                if (nd < dist.GetValueOrDefault(to, int.MaxValue))
                {
                    dist[to] = nd;
                    queue.Enqueue(to, nd);
                }
            }
        }
        return dist;
    }
    #endregion
}
