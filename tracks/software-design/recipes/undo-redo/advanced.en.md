---
title: "Undo/redo: production-ready"
lang: en
track: software-design
kind: recipe
doc: advanced
slug: undo-redo
part: 2
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Undo/redo: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md).

## What is added

A working editor needs four more things: commands with a position and deletion (which remembers what was removed), **merging** of small actions, a **depth limit** and **macro commands**:
```csharp
public class Document { public string Text { get; set; } = ""; }

public interface ICommand
{
    void Do();
    void Undo();
    bool TryMerge(ICommand next) => false;                           // by default commands are not merged
}

public class InsertAt(Document doc, int pos, string text) : ICommand
{
    public int Pos => pos;
    public string Text { get; private set; } = text;
    public void Do() => doc.Text = doc.Text.Insert(pos, Text);
    public void Undo() => doc.Text = doc.Text.Remove(pos, Text.Length);
    public bool TryMerge(ICommand next)                              // typing "a", "b", "c" becomes one undo step
    {
        if (next is InsertAt n && n.Pos == pos + Text.Length) { Text += n.Text; return true; }
        return false;
    }
}

public class DeleteAt(Document doc, int pos, int length) : ICommand
{
    private string _removed = "";                                    // captured on Do: needed to restore on Undo
    public void Do() { _removed = doc.Text.Substring(pos, length); doc.Text = doc.Text.Remove(pos, length); }
    public void Undo() => doc.Text = doc.Text.Insert(pos, _removed);
}

public class Macro(IEnumerable<ICommand> steps) : ICommand
{
    private readonly List<ICommand> _steps = steps.ToList();
    public void Do() { foreach (var s in _steps) s.Do(); }
    public void Undo() { foreach (var s in Enumerable.Reverse(_steps)) s.Undo(); }   // reverse order
}

public class History(int limit)
{
    private readonly LinkedList<ICommand> _undo = new();
    private readonly Stack<ICommand> _redo = new();

    public void Execute(ICommand c)
    {
        c.Do();
        _redo.Clear();
        if (_undo.Last is { } last && last.Value.TryMerge(c)) return;      // merged: no new step
        _undo.AddLast(c);
        if (_undo.Count > limit) _undo.RemoveFirst();                      // bounded memory
    }

    public void Undo()
    {
        if (_undo.Last is not { } last) return;
        _undo.RemoveLast(); last.Value.Undo(); _redo.Push(last.Value);
    }

    public int Depth => _undo.Count;
}

public static class Demo
{
    public static void Run()
    {
        var doc = new Document();
        var h = new History(limit: 3);
        foreach (var (ch, i) in "abc".Select((c, i) => (c, i))) h.Execute(new InsertAt(doc, i, ch.ToString()));
        Console.WriteLine($"typed 'abc': '{doc.Text}', undo steps: {h.Depth}");   // merged into one step
        h.Execute(new DeleteAt(doc, 0, 1));
        h.Undo();
        Console.WriteLine($"delete+undo: '{doc.Text}'");
        h.Execute(new Macro(new ICommand[] { new InsertAt(doc, 3, "!"), new DeleteAt(doc, 0, 1) }));
        Console.WriteLine($"macro: '{doc.Text}'");
        h.Undo();
        Console.WriteLine($"macro undone: '{doc.Text}'");
        for (var i = 0; i < 5; i++) h.Execute(new InsertAt(doc, 0, "x"));       // not adjacent, so not merged
        Console.WriteLine($"after 5 separate inserts, history depth capped at {h.Depth}");
    }
}
```

```python
class Document:
    def __init__(self): self.text = ""

class InsertAt:
    def __init__(self, doc, pos, text): self.doc, self.pos, self.text = doc, pos, text
    def do(self): self.doc.text = self.doc.text[: self.pos] + self.text + self.doc.text[self.pos:]
    def undo(self): self.doc.text = self.doc.text[: self.pos] + self.doc.text[self.pos + len(self.text):]
    def try_merge(self, nxt):                                    # typing "a", "b", "c" becomes one undo step
        if isinstance(nxt, InsertAt) and nxt.pos == self.pos + len(self.text):
            self.text += nxt.text
            return True
        return False

class DeleteAt:
    def __init__(self, doc, pos, length): self.doc, self.pos, self.length, self.removed = doc, pos, length, ""
    def do(self):                                                # captured on do: needed to restore on undo
        t = self.doc.text
        self.removed = t[self.pos: self.pos + self.length]
        self.doc.text = t[: self.pos] + t[self.pos + self.length:]
    def undo(self): self.doc.text = self.doc.text[: self.pos] + self.removed + self.doc.text[self.pos:]
    def try_merge(self, nxt): return False

class Macro:
    def __init__(self, steps): self.steps = list(steps)
    def do(self):
        for s in self.steps: s.do()
    def undo(self):
        for s in reversed(self.steps): s.undo()                  # reverse order
    def try_merge(self, nxt): return False

class History:
    def __init__(self, limit): self.limit, self._undo, self._redo = limit, [], []
    def execute(self, cmd):
        cmd.do()
        self._redo.clear()
        if self._undo and self._undo[-1].try_merge(cmd): return   # merged: no new step
        self._undo.append(cmd)
        if len(self._undo) > self.limit: self._undo.pop(0)         # bounded memory
    def undo(self):
        if not self._undo: return
        cmd = self._undo.pop(); cmd.undo(); self._redo.append(cmd)
    @property
    def depth(self): return len(self._undo)

doc, h = Document(), History(limit=3)
for i, ch in enumerate("abc"): h.execute(InsertAt(doc, i, ch))
print(f"typed 'abc': '{doc.text}', undo steps: {h.depth}")       # merged into one step
h.execute(DeleteAt(doc, 0, 1))
h.undo()
print(f"delete+undo: '{doc.text}'")
h.execute(Macro([InsertAt(doc, 3, "!"), DeleteAt(doc, 0, 1)]))
print(f"macro: '{doc.text}'")
h.undo()
print(f"macro undone: '{doc.text}'")
for _ in range(5): h.execute(InsertAt(doc, 0, "x"))             # not adjacent, so not merged
print(f"after 5 separate inserts, history depth capped at {h.depth}")
```

```text
typed 'abc': 'abc', undo steps: 1
delete+undo: 'abc'
macro: 'bc!'
macro undone: 'abc'
after 5 separate inserts, history depth capped at 3
```

- **Merging.** Typing "a", "b", "c" at adjacent positions became one command: `undo steps: 1`. The command merges itself (`TryMerge`), the history only asks.
- **Deletion remembers what was removed.** `DeleteAt` captures the text in `Do`: without it `Undo` has nothing to restore.
- **A macro command** executes steps in order and rolls them back in reverse order.
- **A depth limit.** After five non-adjacent inserts the depth stayed 3: the oldest steps are evicted.

## Snapshots instead of commands

If inverse operations are hard to write, keep the whole state ([Memento](../../modules/06-behavioral-patterns-2/advanced.en.md)). A cursor points at the current snapshot; saving truncates the redo branch:
```csharp
// Snapshot-based undo: store whole states, no inverse operations to write
public class SnapshotHistory(int limit)
{
    private readonly List<string> _states = new();                  // immutable strings are safe snapshots
    private int _cursor = -1;

    public void Save(string state)
    {
        _states.RemoveRange(_cursor + 1, _states.Count - _cursor - 1);   // drop the redo branch
        _states.Add(state);
        if (_states.Count > limit) _states.RemoveAt(0);
        _cursor = _states.Count - 1;
    }
    public string? Undo() => _cursor > 0 ? _states[--_cursor] : null;
    public string? Redo() => _cursor < _states.Count - 1 ? _states[++_cursor] : null;
}

public static class Demo
{
    public static void Run()
    {
        var h = new SnapshotHistory(limit: 3);
        foreach (var s in new[] { "a", "ab", "abc" }) h.Save(s);
        Console.WriteLine($"undo: {h.Undo()}, undo: {h.Undo()}, undo: {h.Undo() ?? "(nothing)"}");
        Console.WriteLine($"redo: {h.Redo()}");
        h.Save("ax");
        Console.WriteLine($"redo after new save: {h.Redo() ?? "(nothing)"}");
    }
}
```

```python
# Snapshot-based undo: store whole states, no inverse operations to write
class SnapshotHistory:
    def __init__(self, limit): self.limit, self._states, self._cursor = limit, [], -1

    def save(self, state):                                       # immutable strings are safe snapshots
        del self._states[self._cursor + 1:]                      # drop the redo branch
        self._states.append(state)
        if len(self._states) > self.limit: self._states.pop(0)
        self._cursor = len(self._states) - 1

    def undo(self):
        if self._cursor > 0:
            self._cursor -= 1
            return self._states[self._cursor]

    def redo(self):
        if self._cursor < len(self._states) - 1:
            self._cursor += 1
            return self._states[self._cursor]

h = SnapshotHistory(limit=3)
for s in ("a", "ab", "abc"): h.save(s)
print(f"undo: {h.undo()}, undo: {h.undo()}, undo: {h.undo() or '(nothing)'}")
print(f"redo: {h.redo()}")
h.save("ax")
print(f"redo after new save: {h.redo() or '(nothing)'}")
```

```text
undo: ab, undo: a, undo: (nothing)
redo: ab
redo after new save: (nothing)
```

Snapshots here are immutable strings, so there is nothing to copy. For mutable state a snapshot must be a **copy** (otherwise editing the live object changes the snapshot too).

## How to choose

| Criterion | Commands | Snapshots |
|---|---|---|
| Memory | small (a delta) | proportional to the state size |
| Code | an inverse operation per action | one way to make a copy |
| Complex side structures | must be rolled back carefully | simpler: the whole state is taken |
| Merging and step names ("Undo: insert") | natural | names must be added |
| Collaboration and a change log | suitable | worse |

## Best practices

- Test the "do and undo" pair for each command: the state must return exactly.
- Limit the history depth.
- Merge only homogeneous adjacent actions.
- Give commands a name for the UI ("Undo: delete").
- Do not put irreversible actions into the history.

## Common mistakes

- ❌ A snapshot of a mutable object without a copy → ✅ copy or use immutable data.
- ❌ Merging commands before their `Do` has run → ✅ merge after execution.
- ❌ Rolling a macro back in forward order → ✅ in reverse order.
- ❌ An unbounded history → ✅ a depth limit.

## Related materials

- Before: [the minimal solution](basics.en.md)
- Next: [scale and edge cases](expert.en.md)
- Patterns: [05 · Command](../../modules/05-behavioral-patterns-1/advanced.en.md), [06 · Memento](../../modules/06-behavioral-patterns-2/advanced.en.md)

## Sources

- [Memento (Refactoring.Guru)](https://refactoring.guru/design-patterns/memento)
- [`LinkedList<T>` Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.linkedlist-1)
- [Data model — Python documentation](https://docs.python.org/3/reference/datamodel.html)
