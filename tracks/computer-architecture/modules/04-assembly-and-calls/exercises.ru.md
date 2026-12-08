---
title: "Упражнения: ассемблер и вызовы функций"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: ассемблер и вызовы функций

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Стековый калькулятор

**Задача:** вычисли выражение в обратной польской записи.

**Ожидаемый результат:**

```text
9
```

<details><summary>Подсказка</summary>

Порядок извлечения важен для вычитания.

</details>

<details><summary>Решение</summary>

```python
def evaluate(tokens):
    stack = []
    for t in tokens.split():
        if t.lstrip("-").isdigit():
            stack.append(int(t))
        else:
            b, a = stack.pop(), stack.pop()
            stack.append({"+": a + b, "-": a - b, "*": a * b}[t])
    return stack.pop()

print(evaluate("3 4 + 2 * 5 -"))
```

```text
9
```

Так работают стековые виртуальные машины.

</details>

## 2. 🟡 Рекурсия без рекурсии

**Задача:** вычисли факториал с явным стеком.

**Ожидаемый результат:**

```text
120 1
```

<details><summary>Подсказка</summary>

Сначала накопи отложенную работу, потом выполни.

</details>

<details><summary>Решение</summary>

```python
def factorial_iterative(n):
    stack, result = [], 1
    while n > 1:                 # "going down": remember the work
        stack.append(n)
        n -= 1
    while stack:                 # "coming back": finish it
        result *= stack.pop()
    return result

print(factorial_iterative(5), factorial_iterative(1))
```

```text
120 1
```

Явный стек ограничен только памятью.

</details>

## 3. 🔴 Глубина вызовов

**Задача:** по журналу `call`/`ret` найди максимальную глубину.

**Ожидаемый результат:**

```text
2 unbalanced
```

<details><summary>Подсказка</summary>

Глубина не может стать отрицательной.

</details>

<details><summary>Решение</summary>

```python
def max_depth(trace):
    depth = best = 0
    for event in trace:
        depth += 1 if event == "call" else -1
        if depth < 0:
            return "unbalanced"
        best = max(best, depth)
    return best if depth == 0 else "unbalanced"

print(max_depth(["call", "call", "ret", "call", "ret", "ret"]), max_depth(["call", "ret", "ret"]))
```

```text
2 unbalanced
```

Несбалансированный журнал означает ошибку или потерянные события.

</details>
