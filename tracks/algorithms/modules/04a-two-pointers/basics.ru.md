---
title: "Два указателя и скользящее окно: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Два указателя и скользящее окно: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [оценка сложности](../01-complexity-analysis/basics.ru.md), [массивы](../02-arrays-and-linked-lists/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Магазину нужны два товара ровно на сумму подарочной карты и лучшая по выручке неделя. Наивно это двойной цикл. К концу модуля читатель решает такие задачи за один проход.

## Подготовка

Python 3.12+, без библиотек.

## Модель: две закладки

Вместо перечитывания книги для каждой пары страниц держат две закладки и двигают только их. Важно, что закладки не возвращаются назад.

```mermaid
flowchart LR
  L["left"] --> A["… array …"]
  A --> R["right"]
  L -.->|sum too small: move right| L
  R -.->|sum too large: move left| R
```

## Встречные указатели

```python
def pair_with_sum(prices: list[int], target: int) -> tuple[int, int] | None:
    """prices must be sorted."""
    left, right = 0, len(prices) - 1
    while left < right:
        total = prices[left] + prices[right]
        if total == target:
            return left, right
        if total < target:
            left += 1
        else:
            right -= 1
    return None


print(pair_with_sum([200, 350, 500, 750, 900], 1100))
print(pair_with_sum([200, 350, 500], 1000))
```

```text
(0, 4)
None
```

Почему ничего не пропускается: если сумма мала, то `prices[left]` не подходит ни с каким оставшимся элементом (все они не больше `prices[right]`), и его можно отбросить. Для большой суммы рассуждение симметрично.

## Чтение и запись

```python
def dedupe_sorted(items: list[int]) -> int:
    write = 0
    for value in items:
        if write == 0 or items[write - 1] != value:
            items[write] = value
            write += 1
    return write


data = [1, 1, 2, 2, 2, 5]
n = dedupe_sorted(data)
print(n, data[:n], data)
```

```text
3 [1, 2, 5] [1, 2, 5, 2, 2, 5]
```

Полезная часть — первые `n` элементов; хвост остаётся мусором. Дополнительной памяти не нужно.

## Окно фиксированной длины

```python
def best_window(sales: list[int], k: int) -> int:
    window = sum(sales[:k])
    best = window
    for i in range(k, len(sales)):
        window += sales[i] - sales[i - k]
        best = max(best, window)
    return best


print(best_window([4, 2, 9, 1, 7, 3], 3))
```

```text
17
```

Соседние окна отличаются двумя элементами, поэтому сумму не считают заново: O(n) вместо O(n·k).

## Когда использовать

| Задача | Приём | Иначе |
|---|---|---|
| пара с суммой, массив отсортирован | встречные указатели | хеш-таблица, если порядка нет |
| убрать элементы на месте | чтение и запись | новый список, если память не важна |
| лучший отрезок длины k | фиксированное окно | — |

## Попробуйте сами

<details>
<summary>Вызовите <code>pair_with_sum</code> на неотсортированном списке.</summary>

Возможен ложный `None`: доказательство отбрасывания опирается на порядок.

</details>

<details>
<summary>Что вернёт <code>best_window</code>, если k больше длины?</summary>

Сумму всего списка: срез короче, цикл не выполняется. Если это ошибка, проверьте явно.

</details>

## Ошибки новичка

- ❌ `left <= right` для пары → ✅ `left < right`, иначе элемент берётся дважды.
- ❌ Пересчитывать `sum` окна в цикле.
- ❌ Забыть про предусловие сортировки.

## Итоги

- Указатели не возвращаются — это даёт O(n).
- Корректность объясняется тем, что отброшенное не может войти в ответ.
- Окно хранит накопленное состояние.

**Дальше:** окно переменной длины — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Массивы](../02-arrays-and-linked-lists/basics.ru.md)

## Источники

- [Python: sequence types](https://docs.python.org/3/library/stdtypes.html#sequence-types-list-tuple-range)
