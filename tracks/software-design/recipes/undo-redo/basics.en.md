---
title: "Undo/redo: the minimal solution"
lang: en
track: software-design
kind: recipe
doc: basics
slug: undo-redo
part: 2
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Undo/redo: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## The task

The user types text, undoes the last action, redoes the undone one. If after an undo they perform a new action, redo is no longer available.

## A command and a history

A command is an object with two operations: `Do` applies the change, `Undo` returns the previous state. The history is two stacks: executed commands and undone ones. Executing a new command clears the redo stack:
```csharp
public interface ICommand { void Do(); void Undo(); }

public class Document { public string Text { get; set; } = ""; }

public class Append(Document doc, string text) : ICommand
{
    public void Do() => doc.Text += text;
    public void Undo() => doc.Text = doc.Text[..^text.Length];       // exact inverse of Do
}

public class History
{
    private readonly Stack<ICommand> _undo = new();
    private readonly Stack<ICommand> _redo = new();

    public void Execute(ICommand c)
    {
        c.Do();
        _undo.Push(c);
        _redo.Clear();                                              // a new action invalidates the redo branch
    }

    public bool Undo()
    {
        if (_undo.Count == 0) return false;
        var c = _undo.Pop(); c.Undo(); _redo.Push(c);
        return true;
    }

    public bool Redo()
    {
        if (_redo.Count == 0) return false;
        var c = _redo.Pop(); c.Do(); _undo.Push(c);
        return true;
    }
}

public static class Demo
{
    public static void Run()
    {
        var doc = new Document();
        var history = new History();
        history.Execute(new Append(doc, "Hello"));
        history.Execute(new Append(doc, ", world"));
        Console.WriteLine($"typed:  '{doc.Text}'");
        history.Undo();
        Console.WriteLine($"undo:   '{doc.Text}'");
        history.Redo();
        Console.WriteLine($"redo:   '{doc.Text}'");
        history.Undo();
        history.Execute(new Append(doc, "!"));
        Console.WriteLine($"branch: '{doc.Text}', redo possible: {history.Redo()}");
    }
}
```

```python
class Document:
    def __init__(self): self.text = ""

class Append:
    def __init__(self, doc, text): self.doc, self.text = doc, text
    def do(self): self.doc.text += self.text
    def undo(self): self.doc.text = self.doc.text[: -len(self.text)]    # exact inverse of do

class History:
    def __init__(self): self._undo, self._redo = [], []

    def execute(self, cmd):
        cmd.do()
        self._undo.append(cmd)
        self._redo.clear()                                             # a new action invalidates the redo branch

    def undo(self):
        if not self._undo: return False
        cmd = self._undo.pop(); cmd.undo(); self._redo.append(cmd)
        return True

    def redo(self):
        if not self._redo: return False
        cmd = self._redo.pop(); cmd.do(); self._undo.append(cmd)
        return True

doc, history = Document(), History()
history.execute(Append(doc, "Hello"))
history.execute(Append(doc, ", world"))
print(f"typed:  '{doc.text}'")
history.undo()
print(f"undo:   '{doc.text}'")
history.redo()
print(f"redo:   '{doc.text}'")
history.undo()
history.execute(Append(doc, "!"))
print(f"branch: '{doc.text}', redo possible: {history.redo()}")
```

```text
typed:  'Hello, world'
undo:   'Hello'
redo:   'Hello, world'
branch: 'Hello!', redo possible: False
```

What matters here:

- `Undo` exactly reverses `Do`: for appending text it cuts off exactly what was appended.
- The command does not know about the stacks; the history does not know about command types ([Command](../../modules/05-behavioral-patterns-1/basics.en.md)).
- The last line: after an undo and a new action `Redo` returned `False` because the redo stack was cleared. Otherwise redo would apply an old action to a new state.

## Common beginner mistakes

- ❌ Not clearing the redo stack on a new action → ✅ clear it in `Execute`.
- ❌ The inverse operation is not symmetric to the forward one → ✅ check the "do and undo" pair with a test.
- ❌ A command keeps a reference to mutable state instead of a value → ✅ store what is needed for rollback.
- ❌ Undoing when the stack is empty without a check → ✅ return a success flag.

## Related materials

- Next: [production-ready](advanced.en.md)
- Pattern: [05 · Command](../../modules/05-behavioral-patterns-1/basics.en.md)

## Sources

- [Command (Refactoring.Guru)](https://refactoring.guru/design-patterns/command)
- [Memento (Refactoring.Guru)](https://refactoring.guru/design-patterns/memento)
- [`Stack<T>` Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.stack-1)
