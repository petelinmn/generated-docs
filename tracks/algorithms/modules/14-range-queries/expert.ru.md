---
title: "Запросы на отрезках и префиксные деревья: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Запросы на отрезках и префиксные деревья: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Отложенные изменения.** Если отрезок узла целиком входит в изменяемый, значение узла обновляется сразу, а для детей запоминается долг; он передаётся вниз, только когда туда придётся спуститься.

```python
class RangeAddSum:
    def __init__(self, n):
        self.n = n
        self.sum = [0] * (4 * n)
        self.lazy = [0] * (4 * n)

    def _apply(self, node, lo, hi, value):
        self.sum[node] += value * (hi - lo)
        self.lazy[node] += value

    def _push(self, node, lo, mid, hi):
        if self.lazy[node]:
            self._apply(2 * node, lo, mid, self.lazy[node])
            self._apply(2 * node + 1, mid, hi, self.lazy[node])
            self.lazy[node] = 0

    def add(self, l, r, value, node=1, lo=0, hi=None):
        hi = self.n if hi is None else hi
        if r <= lo or hi <= l:
            return
        if l <= lo and hi <= r:
            self._apply(node, lo, hi, value)          # postpone work for children
            return
        mid = (lo + hi) // 2
        self._push(node, lo, mid, hi)
        self.add(l, r, value, 2 * node, lo, mid)
        self.add(l, r, value, 2 * node + 1, mid, hi)
        self.sum[node] = self.sum[2 * node] + self.sum[2 * node + 1]

    def query(self, l, r, node=1, lo=0, hi=None):
        hi = self.n if hi is None else hi
        if r <= lo or hi <= l:
            return 0
        if l <= lo and hi <= r:
            return self.sum[node]
        mid = (lo + hi) // 2
        self._push(node, lo, mid, hi)
        return self.query(l, r, 2 * node, lo, mid) + self.query(l, r, 2 * node + 1, mid, hi)

t = RangeAddSum(8)
t.add(1, 5, 3)
t.add(0, 8, 1)
print(t.query(0, 8), t.query(4, 6))
```

```text
20 5
```

**Разреженная таблица** хранит минимум каждого блока длины `2ᵏ`. Любой отрезок покрывается двумя блоками с перекрытием.

```python
a = [5, 2, 8, 1, 9, 3]
table = [a]
for k in range(1, len(a).bit_length()):
    prev, half = table[-1], 1 << (k - 1)
    table.append([min(prev[i], prev[i + half]) for i in range(len(prev) - half)])

def range_min(l, r):                  # [l, r), static data only
    k = (r - l).bit_length() - 1
    return min(table[k][l], table[k][r - (1 << k)])   # overlap is harmless for min

print(range_min(0, 3), range_min(4, 6))
```

```text
2 3
```

## Справочник

| Структура | Построение | Запрос | Изменение | Память |
|---|---|---|---|---|
| префиксные суммы | `O(n)` | `O(1)` | `O(n)` | `O(n)` |
| разностный массив | `O(n)` | `O(n)` | отрезок `O(1)` | `O(n)` |
| Фенвик | `O(n)` или `O(n log n)` | `O(log n)` | `O(log n)` | `O(n)` |
| дерево отрезков | `O(n)` | `O(log n)` | `O(log n)` | `2n`–`4n` |
| разреженная таблица | `O(n log n)` | `O(1)` | нет | `O(n log n)` |
| корневая декомпозиция | `O(n)` | `O(√n)` | `O(1)` или `O(√n)` | `O(n)` |

Требования к операции: дереву отрезков нужна ассоциативность; префиксным суммам и Фенвику для запроса отрезка — обратимость; разреженной таблице за `O(1)` — идемпотентность (min, max, gcd).

## Подвохи

### Порядок при некоммутативной операции

```python
def combine(a, b):                     # string concatenation is not commutative
    return a + b

data = list("abcdefgh")
n = len(data)
t = [""] * n + data
for i in range(n - 1, 0, -1):
    t[i] = combine(t[2 * i], t[2 * i + 1])

def query(l, r, keep_order):
    left_part, right_part = "", ""
    l += n; r += n
    while l < r:
        if l & 1:
            left_part += t[l]; l += 1
        if r & 1:
            r -= 1
            right_part = t[r] + right_part if keep_order else right_part + t[r]
        l //= 2; r //= 2
    return left_part + right_part

print(query(0, 7, True), query(0, 7, False))
```

```text
abcdefg gefabcd
```

### Перекрытие годится не всем операциям

```python
a = [1, 2, 3, 4, 5, 6]
blocks = (sum(a[0:4]), sum(a[2:6]))
print(sum(blocks), "but the real sum is", sum(a))
```

```text
28 but the real sum is 21
```

### Индексы Фенвика начинаются с 1

```python
i = 0
print(i & -i, "-> a Fenwick update starting at index 0 would never move")
```

```text
0 -> a Fenwick update starting at index 0 would never move
```

### Забытый push

Без передачи отложенного значения детям запрос внутри изменённого отрезка вернёт старые данные — ошибка проявляется не на всех тестах, поэтому нужны случайные проверки.

## Компромиссы и альтернативы

- **Фенвик или дерево отрезков:** первый короче и быстрее, второй гибче.
- **Память или скорость:** разреженная таблица тратит в `log n` раз больше ради `O(1)`.
- **Чистый Python или NumPy:** для массовых операций векторизация быстрее любой структуры на списках.

## Вопросы с собеседований

**1. Когда достаточно префиксных сумм?**

<details><summary>Ответ</summary>

Данные не меняются.

</details>

**2. Что делает `i & -i`?**

<details><summary>Ответ</summary>

Выделяет младший установленный бит.

</details>

**3. Какие операции поддерживает дерево отрезков?**

<details><summary>Ответ</summary>

Любые ассоциативные с нейтральным элементом.

</details>

**4. Почему lazy даёт `O(log n)` на отрезок?**

<details><summary>Ответ</summary>

Отрезок разбивается на `O(log n)` узлов, глубже спускаться не нужно.

</details>

**5. Почему разреженная таблица не для суммы за O(1)?**

<details><summary>Ответ</summary>

Перекрывающиеся блоки считались бы дважды.

</details>

**6. Как посчитать подмассивы с суммой k?**

<details><summary>Ответ</summary>

Префиксные суммы и счётчик встреченных значений.

</details>

**7. Как посчитать инверсии?**

<details><summary>Ответ</summary>

Фенвиком по рангам или сортировкой слиянием.

</details>

**8. Что такое сжатие координат?**

<details><summary>Ответ</summary>

Замена больших значений их рангами.

</details>

**9. Сколько памяти нужно рекурсивному дереву отрезков?**

<details><summary>Ответ</summary>

Массив из `4n` с запасом.

</details>

**10. Что взять для минимума без изменений?**

<details><summary>Ответ</summary>

Разреженную таблицу.

</details>

## Шпаргалка

| Нужно | Структура |
|---|---|
| суммы без изменений | префиксы |
| прибавить к отрезкам, читать в конце | разности |
| суммы с изменениями | Фенвик |
| минимум с изменениями | дерево отрезков |
| изменять отрезки и спрашивать | lazy |
| минимум без изменений | разреженная таблица |

## Связанные материалы

- [Скользящее окно и массивы](../02-arrays-and-linked-lists/overview.ru.md)
- [Вероятностные структуры](../15-probabilistic-structures/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [cp-algorithms: Sparse Table](https://cp-algorithms.com/data_structures/sparse-table.html)
- [cp-algorithms: Sqrt Decomposition](https://cp-algorithms.com/data_structures/sqrt_decomposition.html)
