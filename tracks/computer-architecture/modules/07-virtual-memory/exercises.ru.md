---
title: "Упражнения: виртуальная память и ввод-вывод"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: виртуальная память и ввод-вывод

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Размер страницы

**Задача:** раздели адрес на номер страницы и смещение для 4 и 16 КиБ.

**Ожидаемый результат:**

```text
(2, 1808) (0, 10000)
```

<details><summary>Подсказка</summary>

`divmod` или `//` и `%`.

</details>

<details><summary>Решение</summary>

```python
def split(va, page):
    return va // page, va % page

print(split(10000, 4096), split(10000, 16384))
```

```text
(2, 1808) (0, 10000)
```

Один адрес попадает на разные страницы при разном размере.

</details>

## 2. 🟡 LRU-замещение

**Задача:** посчитай промахи LRU и сравни с FIFO из уровня 2.

**Ожидаемый результат:**

```text
10 8
```

<details><summary>Подсказка</summary>

Перемещай использованную страницу в конец.

</details>

<details><summary>Решение</summary>

```python
def lru_faults(references, frames):
    memory, faults = [], 0
    for page in references:
        if page in memory:
            memory.remove(page)
        else:
            faults += 1
            if len(memory) == frames:
                memory.pop(0)
        memory.append(page)
    return faults

refs = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5]
print(lru_faults(refs, 3), lru_faults(refs, 4))
```

```text
10 8
```

У LRU нет аномалии Белади: больше фреймов не даёт больше промахов.

</details>

## 3. 🔴 Эффективное время доступа

**Задача:** учти вероятность попадания в TLB и обход 4 уровней.

**Ожидаемый результат:**

```text
105.0 181.0
```

<details><summary>Подсказка</summary>

Промах добавляет чтения таблиц.

</details>

<details><summary>Решение</summary>

```python
def effective_access(tlb_hit, tlb_ns, memory_ns, levels=4):
    hit = tlb_ns + memory_ns
    miss = tlb_ns + levels * memory_ns + memory_ns
    return round(tlb_hit * hit + (1 - tlb_hit) * miss, 1)

print(effective_access(0.99, 1, 100), effective_access(0.80, 1, 100))
```

```text
105.0 181.0
```

Реальные процессоры кешируют и записи таблиц, поэтому обход обычно дешевле.

</details>
