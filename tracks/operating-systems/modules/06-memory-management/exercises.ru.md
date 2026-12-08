---
title: "Упражнения: управление памятью"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: управление памятью

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сегментная трансляция

**Задача:** переведи (сегмент, смещение) в адрес с проверкой предела.

**Ожидаемый результат:**

```text
1010 segmentation fault
```

<details><summary>Подсказка</summary>

Смещение должно быть меньше предела.

</details>

<details><summary>Решение</summary>

```python
def segment_translate(table, segment, offset):
    base, limit = table[segment]
    if offset >= limit:
        return "segmentation fault"
    return base + offset

table = {0: (1000, 400), 1: (5000, 100)}
print(segment_translate(table, 0, 10), segment_translate(table, 1, 100))
```

```text
1010 segmentation fault
```

Отсюда и название ошибки segmentation fault.

</details>

## 2. 🟡 Потери на страницах

**Задача:** посчитай внутреннюю фрагментацию для двух размеров страниц.

**Ожидаемый результат:**

```text
7287 6282359
```

<details><summary>Подсказка</summary>

`-size % page` — остаток до целой страницы.

</details>

<details><summary>Решение</summary>

```python
def waste(sizes, page=4096):
    return sum(-size % page for size in sizes)

print(waste([1, 4096, 5000]), waste([1, 4096, 5000], page=2 * 1024 * 1024))
```

```text
7287 6282359
```

Большие страницы расточительны для мелких областей.

</details>

## 3. 🔴 Список свободных блоков

**Задача:** реализуй выделение и освобождение со склейкой с обеих сторон.

**Ожидаемый результат:**

```text
{0: 100}
```

<details><summary>Подсказка</summary>

Проверь блок справа и слева.

</details>

<details><summary>Решение</summary>

```python
class FreeList:
    def __init__(self, size):
        self.holes, self.used = {0: size}, {}

    def alloc(self, n):
        for start, length in sorted(self.holes.items()):
            if length >= n:
                del self.holes[start]
                if length > n:
                    self.holes[start + n] = length - n
                self.used[start] = n
                return start

    def free(self, start):
        size = self.used.pop(start)
        if start + size in self.holes:
            size += self.holes.pop(start + size)
        for s, length in list(self.holes.items()):
            if s + length == start:
                start, size = s, size + length
                del self.holes[s]
        self.holes[start] = size

f = FreeList(100)
a, b, c = f.alloc(30), f.alloc(30), f.alloc(40)
f.free(a); f.free(c); f.free(b)
print(f.holes)
```

```text
{0: 100}
```

После освобождения всего остаётся один большой блок.

</details>
