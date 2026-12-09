---
title: "Промежуточное представление и оптимизации: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 07-intermediate-representation
part: 4
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Промежуточное представление и оптимизации: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

## Упражнение 1 🟢. Базовые блоки

Для программы, записанной строками, найдите лидеров и разбейте код на базовые блоки.

<details>
<summary>Подсказка</summary>

Лидеры: индекс 0, каждая метка (строка на `:`) и каждая инструкция сразу после `jump` или `if`.

</details>

<details>
<summary>Решение</summary>

```python
def leaders(code):
    """Indices where a basic block starts: the first instruction, every label, every instruction after a jump."""
    result = {0}
    for i, line in enumerate(code):
        if line.endswith(":"):
            result.add(i)
        if line.startswith(("jump", "if")) and i + 1 < len(code):
            result.add(i + 1)
    return sorted(result)


code = ["i = 0",
        "loop:",
        "if i >= 3 goto done",
        "print i",
        "i = i + 1",
        "jump loop",
        "done:",
        "print 99"]
starts = leaders(code)
print(starts)
for a, b in zip(starts, starts[1:] + [len(code)]):
    print(code[a:b])
```

```text
[0, 1, 3, 6]
['i = 0']
['loop:', 'if i >= 3 goto done']
['print i', 'i = i + 1', 'jump loop']
['done:', 'print 99']
```

</details>

## Упражнение 2 🟡. Живость переменных

Для прямолинейного блока вычислите множество живых переменных перед каждой инструкцией, идя с конца. На выходе из блока жива `x`.

<details>
<summary>Подсказка</summary>

Идите назад: удалите из множества приёмник инструкции, затем добавьте её операнды.

</details>

<details>
<summary>Решение</summary>

```python
def live_before(block, live_out):
    """Backward liveness for a straight-line block of (dst, operands) pairs; returns the live set before each line."""
    live, result = set(live_out), []
    for dst, operands in reversed(block):
        live.discard(dst)                                    # the old value of dst is overwritten here
        live |= set(operands)                                # the operands are read here
        result.append(sorted(live))
    return result[::-1]


block = [("t0", ["a", "b"]),            # t0 = a + b
         ("t1", ["t0", "c"]),           # t1 = t0 * c
         ("x", ["t1"]),                 # x = t1
         ("y", ["a"])]                  # y = a
for line, live in zip(block, live_before(block, {"x"})):
    print(line[0], "<-", line[1], "| live before:", live)
```

```text
t0 <- ['a', 'b'] | live before: ['a', 'b', 'c']
t1 <- ['t0', 'c'] | live before: ['a', 'c', 't0']
x <- ['t1'] | live before: ['a', 't1']
y <- ['a'] | live before: ['a', 'x']
```

Переменная `y` нигде не читается, поэтому инструкция `y = a` — кандидат на удаление, а `a` и `x` остаются живыми.

</details>

## Упражнение 3 🔴. Общие подвыражения

Реализуйте локальное удаление общих подвыражений: повторное вычисление заменяется копией, но только пока операнды и хранилище результата не переопределены.

<details>
<summary>Подсказка</summary>

Храните словарь «выражение → переменная». При присваивании `dst` удалите записи, где `dst` — операнд или хранилище.

</details>

<details>
<summary>Решение</summary>

```python
def cse(block):
    """Local value numbering over (dst, op, a, b): reuse an earlier result while its operands and holder are intact."""
    available, result = {}, []
    for dst, op, a, b in block:
        key = (op, a, b)
        if key in available:
            result.append((dst, "copy", available[key], None))
        else:
            result.append((dst, op, a, b))
        # dst is redefined: forget expressions that read it or are held in it
        available = {k: h for k, h in available.items() if h != dst and dst not in k[1:]}
        if key not in available and dst not in (a, b):
            available[key] = dst
    return result


block = [("t0", "+", "a", "b"), ("t1", "+", "a", "b"), ("a", "+", "a", "1"), ("t2", "+", "a", "b")]
for instruction in cse(block):
    print(instruction)
```

```text
('t0', '+', 'a', 'b')
('t1', 'copy', 't0', None)
('a', '+', 'a', '1')
('t2', '+', 'a', 'b')
```

Вторая сумма заменена копией `t0`; после `a = a + 1` запись о `a + b` сброшена, поэтому `t2` вычисляется заново.

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
