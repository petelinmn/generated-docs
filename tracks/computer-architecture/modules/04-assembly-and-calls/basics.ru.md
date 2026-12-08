---
title: "Ассемблер и вызовы функций: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ассемблер и вызовы функций: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Трассировка стека, «stack overflow», падение в нативной библиотеке — всё это про то, как функции вызывают друг друга на уровне машины.

## Цикл на C и на ассемблере

```c
int sum(const int *a, long n) {
    int total = 0;
    for (long i = 0; i < n; i++)
        total += a[i];
    return total;
}
```

```asm
; x86-64, System V, Intel syntax (hand-written illustration)
sum:
    xor   eax, eax          ; total = 0
    xor   ecx, ecx          ; i = 0
    jmp   .check
.body:
    add   eax, [rdi+rcx*4]  ; total += a[i]
    inc   rcx
.check:
    cmp   rcx, rsi
    jl    .body             ; while i < n
    ret
```

Тот же порядок действий на Python, где переходы заменены метками:

```python
def sum_like_asm(a):
    eax, rcx, label = 0, 0, "check"
    while True:
        if label == "check":
            label = "body" if rcx < len(a) else "ret"
        elif label == "body":
            eax += a[rcx]
            rcx += 1
            label = "check"
        else:
            return eax

print(sum_like_asm([1, 2, 3, 4]))
```

```text
10
```

## Стек вызовов

Каждый вызов добавляет кадр, возврат его снимает. Последний вызванный возвращается первым.

```python
stack = []

def factorial(n, depth=0):
    stack.append(f"factorial(n={n})")           # a new frame is pushed
    if n == 1:
        print(*stack, sep=" -> ")
        result = 1
    else:
        result = n * factorial(n - 1, depth + 1)
    stack.pop()                                  # the frame is popped on return
    return result

print(factorial(3))
```

```text
factorial(n=3) -> factorial(n=2) -> factorial(n=1)
6
```

## Трассировка

```python
import traceback

def inner():
    return [f.name for f in traceback.extract_stack()[-3:]]

def middle():
    return inner()

def outer():
    return middle()

print(outer())
```

```text
['outer', 'middle', 'inner']
```

```python
def down(n):
    return down(n + 1)

try:
    down(0)
except RecursionError:
    print("RecursionError: the interpreter stops before the real stack overflows")
```

```text
RecursionError: the interpreter stops before the real stack overflows
```

## Ошибки новичка

- ❌ Рекурсия без базового случая → ✅ всегда условие остановки.
- ❌ Читать трассировку сверху вниз как «где упало» → ✅ в Python место ошибки внизу.
- ❌ Возвращать указатель на локальную переменную в C → ✅ кадр после возврата недействителен.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Стек как структура данных](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)

## Источники

- [Python: traceback](https://docs.python.org/3/library/traceback.html)
- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
