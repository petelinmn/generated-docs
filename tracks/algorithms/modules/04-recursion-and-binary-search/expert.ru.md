---
title: "Рекурсия и бинарный поиск: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Рекурсия и бинарный поиск: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Python ограничивает глубину рекурсии, чтобы бесконечная рекурсия закончилась исключением, а не падением процесса. Лимит читается `sys.getrecursionlimit()` и меняется `sys.setrecursionlimit()`; слишком большое значение может привести к аварийному завершению. Оптимизации хвостовых вызовов в CPython нет.

```python
import sys

def countdown(n):
    return 0 if n == 0 else countdown(n - 1)

print(sys.getrecursionlimit())
try:
    countdown(100_000)
except RecursionError:
    print("RecursionError")
```

```text
1000
RecursionError
```

## Справочник

### Виды рекурсии

| Вид | Признак | Пример |
|---|---|---|
| линейная | один вызов | факториал |
| хвостовая | вызов — последнее действие | цикл в форме рекурсии |
| древовидная | несколько вызовов | наивный Фибоначчи |
| взаимная | `f` вызывает `g`, `g` вызывает `f` | разбор выражений |

### Модуль bisect

| Функция | Что делает |
|---|---|
| `bisect_left(a, x, lo=0, hi=len(a), key=None)` | позиция перед равными `x` |
| `bisect_right(...)`, `bisect(...)` | позиция после равных `x` |
| `insort_left`, `insort_right`, `insort` | найти и вставить, `O(n)` |

Параметр `key` появился в Python 3.10. Он применяется к элементам массива, а у `bisect_*` аргумент `x` сравнивается уже с результатом `key`.

```python
from bisect import bisect_left

people = [("ann", 20), ("bob", 30), ("eve", 40)]
print(bisect_left(people, 30, key=lambda p: p[1]))
```

```text
1
```

### Шаблоны бинарного поиска

| Задача | Условие `ok(i)` |
|---|---|
| первый `>= x` | `a[i] >= x` |
| первый `> x` | `a[i] > x` |
| последний `<= x` | (первый `> x`) − 1 |
| граница в повёрнутом массиве | `a[i] <= a[-1]` |

## Подвохи

### Неотсортированные данные не вызывают ошибки

```python
from bisect import bisect_left

a = [5, 1, 4, 2, 3]
i = bisect_left(a, 5)
print(i, 5 in a)
```

```text
5 True
```

Поиск «не нашёл» существующий элемент и молчит.

### Кеш удерживает объекты и растёт

```python
from functools import cache

@cache
def square(n):
    return n * n

for i in range(1000):
    square(i)
print(square.cache_info().currsize)
square.cache_clear()
print(square.cache_info().currsize)
```

```text
1000
0
```

Для долгоживущего процесса используй `lru_cache(maxsize=...)`.

### Мемоизация не отменяет лимит глубины

```python
from functools import cache

@cache
def depth(n):
    return 0 if n == 0 else depth(n - 1) + 1

try:
    depth(100_000)
except RecursionError:
    print("RecursionError")
for i in range(0, 100_001, 500):
    depth(i)
print(depth(100_000))
```

```text
RecursionError
100000
```

Заполнение кеша снизу порциями держит стек неглубоким.

### Середина и переполнение

В Python целые не переполняются, поэтому `(lo + hi) // 2` безопасно. В языках с фиксированной шириной сумма может переполниться; пишут `lo + (hi - lo) / 2`.

## Компромиссы и альтернативы

- **Рекурсия или свой стек:** рекурсия читается проще, свой стек не упирается в лимит.
- **Бинарный поиск или хеш-таблица:** таблица быстрее для точного совпадения, поиск даёт соседей и диапазоны.
- **Мемоизация или табуляция:** первая считает только нужное, вторая не использует стек.

## Вопросы с собеседований

**1. Что обязательно в рекурсивной функции?**

<details><summary>Ответ</summary>

Базовый случай и шаг, который к нему приближает.

</details>

**2. Сколько памяти занимает бинарный поиск?**

<details><summary>Ответ</summary>

Итеративный — `O(1)`, рекурсивный — `O(log n)` стека.

</details>

**3. Есть ли в Python оптимизация хвостовой рекурсии?**

<details><summary>Ответ</summary>

Нет, CPython сохраняет кадр каждого вызова.

</details>

**4. Как найти число вхождений элемента в отсортированном массиве?**

<details><summary>Ответ</summary>

`bisect_right - bisect_left`, `O(log n)`.

</details>

**5. Как искать в повёрнутом отсортированном массиве без повторов?**

<details><summary>Ответ</summary>

Найти точку поворота бинарным поиском по условию `a[i] <= a[-1]`, затем искать в нужной части.

</details>

**6. Когда применим поиск по ответу?**

<details><summary>Ответ</summary>

Когда проверка кандидата монотонна и дешевле, чем прямое построение ответа.

</details>

**7. Какова сложность `insort`?**

<details><summary>Ответ</summary>

`O(n)` из-за сдвига элементов, хотя позиция ищется за `O(log n)`.

</details>

**8. Решите задачу о ханойских башнях: сколько ходов?**

<details><summary>Ответ</summary>

`2ⁿ − 1`: перенести `n−1` дисков, большой диск и снова `n−1`.

</details>

**9. Как переписать рекурсивный обход дерева без рекурсии?**

<details><summary>Ответ</summary>

Явный стек узлов; для post-order нужно помнить, обработаны ли дети.

</details>

**10. Можно ли бинарным поиском искать в связном списке за `O(log n)`?**

<details><summary>Ответ</summary>

Нет: переход к середине сам стоит `O(n)`.

</details>

## Шпаргалка

| Признак задачи | Приём |
|---|---|
| вложенная структура | рекурсия |
| повторяющиеся подзадачи | `cache` |
| отсортировано | `bisect` |
| «минимальное k, при котором можно» | поиск по ответу |

## Связанные материалы

- [Теория вычислений: индукция и инварианты](../../../theory-of-computation/overview.ru.md)
- [Компиляторы: рекурсивный спуск](../../../compilers/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
- [Python: functools](https://docs.python.org/3/library/functools.html)
