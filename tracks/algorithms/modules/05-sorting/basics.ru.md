---
title: "Сортировки: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Сортировки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) и [анализ сложности](../01-complexity-analysis/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

В отсортированных данных легко искать, находить дубликаты, брать лучшие N и сливать два набора.

## Встроенная сортировка

```python
words = ["pear", "Apple", "fig"]
print(sorted(words))
print(sorted(words, key=str.lower))
print(sorted(words, key=len, reverse=True))
words.sort()
print(words)
```

```text
['Apple', 'fig', 'pear']
['Apple', 'fig', 'pear']
['Apple', 'pear', 'fig']
['Apple', 'fig', 'pear']
```

`sorted` возвращает новый список, `list.sort` меняет список и возвращает `None`. `key` вычисляет, по чему сравнивать.

## Сортировка вставками

Берём очередной элемент и сдвигаем его влево на место, как карты в руке.

```python
def insertion_sort(a):
    for i in range(1, len(a)):
        x, j = a[i], i - 1
        while j >= 0 and a[j] > x:
            a[j + 1] = a[j]
            j -= 1
        a[j + 1] = x
    return a

print(insertion_sort([5, 2, 4, 1, 3]))
```

```text
[1, 2, 3, 4, 5]
```

`O(n²)` в худшем случае, `O(n)` для уже отсортированного.

## Сортировка слиянием

Разделить пополам, отсортировать половины, слить.

```python
def merge_sort(a):
    if len(a) <= 1:
        return a
    mid = len(a) // 2
    left, right = merge_sort(a[:mid]), merge_sort(a[mid:])
    result, i, j = [], 0, 0
    while i < len(left) and j < len(right):
        if right[j] < left[i]:
            result.append(right[j])
            j += 1
        else:
            result.append(left[i])
            i += 1
    return result + left[i:] + right[j:]

print(merge_sort([5, 2, 4, 1, 3]))
```

```text
[1, 2, 3, 4, 5]
```

Уровней деления `log n`, на каждом `O(n)` работы: итого `O(n log n)`.

## Ошибки новичка

- ❌ `a = a.sort()` → ✅ `a.sort()` или `a = sorted(a)`.
- ❌ Сортировать, чтобы взять минимум → ✅ `min(a)` за `O(n)`.
- ❌ Сортировать числа, записанные строками → ✅ `key=int`.

## Связанные материалы

- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
