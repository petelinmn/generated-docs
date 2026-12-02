---
title: "Упражнения: undo/redo"
lang: ru
track: software-design
kind: recipe
doc: exercises
slug: undo-redo
part: 2
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: undo/redo

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на [минимальное решение](basics.ru.md).

## 1. 🟢 Команда замены значения

**Задача:** реализуйте команду `SetValue(target, new)`, где `target` — словарь с ключом `"v"`. `Undo` возвращает прежнее значение.

**Ожидаемый результат:** после `do` значение 5, после `undo` — исходное 1.

<details><summary>Подсказка</summary>

Запомните прежнее значение в `do`.

</details>

<details><summary>Решение</summary>

```python
class SetValue:
    def __init__(self, target, new): self.target, self.new, self.old = target, new, None
    def do(self): self.old = self.target["v"]; self.target["v"] = self.new
    def undo(self): self.target["v"] = self.old

d = {"v": 1}
c = SetValue(d, 5)
c.do(); print(d["v"])     # 5
c.undo(); print(d["v"])   # 1
```

</details>

## 2. 🟡 Ограничьте историю

**Задача:** напишите историю с пределом 2. После трёх команд должны остаться две последние.

**Ожидаемый результат:** глубина 2, откатываются только последние две команды.

<details><summary>Подсказка</summary>

После добавления удалите самую старую, если команд больше предела.

</details>

<details><summary>Решение</summary>

```python
class History:
    def __init__(self, limit): self.limit, self.undo_stack = limit, []
    def execute(self, cmd):
        cmd.do()
        self.undo_stack.append(cmd)
        if len(self.undo_stack) > self.limit:
            self.undo_stack.pop(0)

class Inc:
    def __init__(self, d): self.d = d
    def do(self): self.d["v"] += 1
    def undo(self): self.d["v"] -= 1

d = {"v": 0}
h = History(2)
for _ in range(3): h.execute(Inc(d))
print(len(h.undo_stack), d["v"])   # 2 3
```

</details>

## 3. 🔴 Снимки с копированием

**Задача:** историю снимков списка реализуйте так, чтобы правка живого списка не меняла сохранённые снимки.

**Ожидаемый результат:** после изменения исходного списка снимок остаётся прежним.

<details><summary>Подсказка</summary>

Сохраняйте `list(state)` или `tuple(state)`.

</details>

<details><summary>Решение</summary>

```python
state = ["a"]
snapshots = [tuple(state)]      # a copy, not the same reference
state.append("b")
print(snapshots, state)         # [('a',)] ['a', 'b']
```

</details>
