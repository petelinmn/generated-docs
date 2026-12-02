---
title: "Undo/redo: минимальное решение"
lang: ru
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

# Undo/redo: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Задача

Пользователь печатает текст, отменяет последнее действие, повторяет отменённое. Если после отмены он сделал новое действие, повтор больше недоступен.

## Команда и история

Команда — объект с двумя операциями: `Do` применяет изменение, `Undo` возвращает прежнее состояние. История — две стопки: выполненные команды и отменённые. Выполнение новой команды очищает стопку повтора:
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

Что здесь важно:

- `Undo` точно обращает `Do`: для добавления текста — отрезает ровно то, что добавлено.
- Команда не знает о стопках; история не знает о типах команд ([Command](../../modules/05-behavioral-patterns-1/basics.ru.md)).
- Последняя строка: после отмены и нового действия `Redo` вернул `False`, потому что стопка повтора очищена. Иначе повтор применил бы старое действие к новому состоянию.

## Типичные ошибки новичков

- ❌ Не очищать стопку повтора при новом действии → ✅ очищать в `Execute`.
- ❌ Обратная операция не симметрична прямой → ✅ проверять пару «выполнить и отменить» тестом.
- ❌ Команда хранит ссылку на изменяемое состояние вместо значения → ✅ хранить то, что нужно для отката.
- ❌ Отменять, когда стопка пуста, без проверки → ✅ возвращать признак успеха.

## Связанные материалы

- Дальше: [для продакшена](advanced.ru.md)
- Паттерн: [05 · Command](../../modules/05-behavioral-patterns-1/basics.ru.md)

## Источники

- [Command (Refactoring.Guru)](https://refactoring.guru/design-patterns/command)
- [Memento (Refactoring.Guru)](https://refactoring.guru/design-patterns/memento)
- [`Stack<T>` Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.stack-1)
