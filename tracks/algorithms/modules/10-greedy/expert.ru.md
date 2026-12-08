---
title: "Жадные алгоритмы: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Жадные алгоритмы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Доказательство обменом.** Пусть оптимальное решение начинается не с жадного выбора. Заменим его первый элемент жадным: для отрезков новый заканчивается не позже, значит остальные по-прежнему помещаются. Решение не стало хуже; повторяя, получаем жадное.

**Матроиды** — структуры, на которых жадный алгоритм по весам всегда оптимален; пример — лесы графа, отсюда корректность Краскала.

**Приближения.** Для покрытия множеств жадный выбор даёт ответ не хуже оптимума более чем в `H(n) ≈ ln n` раз.

## Справочник

| Задача | Жадный критерий | Оптимален |
|---|---|---|
| максимум непересекающихся отрезков | раньше конец | да |
| минимум точек, покрывающих отрезки | конец отрезка | да |
| минимум максимального опоздания | раньше дедлайн | да |
| минимум суммы времён завершения | короче задача | да |
| дробный рюкзак | цена за вес | да |
| рюкзак 0/1 | цена за вес | нет |
| размен монет | крупнейшая | только для некоторых наборов |
| префиксный код | два самых редких | да |
| покрытие множеств | больше новых | нет, приближение |

## Подвохи

### Жадный рюкзак 0/1 ошибается

```python
items = [(60, 10), (100, 20), (120, 30)]        # (value, weight), capacity 50, items are indivisible
taken, weight, value = [], 0, 0
for v, w in sorted(items, key=lambda i: i[0] / i[1], reverse=True):
    if weight + w <= 50:
        weight, value = weight + w, value + v
print(value, "optimal is", 100 + 120)
```

```text
160 optimal is 220
```

### Жадное покрытие берёт лишнее

```python
def greedy_cover(universe, sets):
    chosen, left = [], set(universe)
    while left:
        name = max(sets, key=lambda n: len(sets[n] & left))
        chosen.append(name)
        left -= sets[name]
    return chosen

sets = {"big": {1, 2, 3, 4}, "left": {1, 2, 5}, "right": {3, 4, 6}}
print(greedy_cover({1, 2, 3, 4, 5, 6}, sets), "optimal is ['left', 'right']")
```

```text
['big', 'left', 'right'] optimal is ['left', 'right']
```

### Границы отрезков

```python
touching = [(1, 2), (2, 3)]

def count(strict):
    n, end = 0, float("-inf")
    for s, e in touching:
        if (s > end) if strict else (s >= end):
            n, end = n + 1, e
    return n

print(count(strict=False), count(strict=True))
```

```text
2 1
```

### Коды Хаффмана не единственны

```python
import heapq

def code_lengths(freqs, order):
    heap = [(f, order(i), [i]) for i, f in enumerate(freqs)]
    heapq.heapify(heap)
    length = [0] * len(freqs)
    n = len(freqs)
    while len(heap) > 1:
        a, b = heapq.heappop(heap), heapq.heappop(heap)
        for i in a[2] + b[2]:
            length[i] += 1
        heapq.heappush(heap, (a[0] + b[0], order(n), a[2] + b[2]))
        n += 1
    return length, sum(f * l for f, l in zip(freqs, length))

print(code_lengths([1, 1, 2, 2], lambda i: i))
print(code_lengths([1, 1, 2, 2], lambda i: -i))
```

```text
([2, 2, 2, 2], 12)
([3, 3, 1, 2], 12)
```

Длины различаются, а суммарная стоимость одинакова. Декодеру нужно то же дерево или соглашение о каноническом коде.

## Компромиссы и альтернативы

- **Жадность или динамика:** первая быстрее и проще, вторая верна там, где выборы взаимозависимы.
- **Точность или скорость:** жадное приближение часто достаточно хорошо на практике.
- **Хаффман или арифметическое кодирование:** второе ближе к энтропии, но сложнее.

## Вопросы с собеседований

**1. Что такое жадный алгоритм?**

<details><summary>Ответ</summary>

Делающий локально лучший выбор без возвратов.

</details>

**2. Какие свойства нужны задаче?**

<details><summary>Ответ</summary>

Жадный выбор и оптимальная подструктура.

</details>

**3. Как доказать корректность?**

<details><summary>Ответ</summary>

Аргументом обмена или тем, что жадное решение «не отстаёт» на каждом шаге.

</details>

**4. Почему сортировать отрезки по концу, а не по длине?**

<details><summary>Ответ</summary>

Короткий отрезок посередине может пересечь два, которые можно было взять.

</details>

**5. Когда жадный размен верен?**

<details><summary>Ответ</summary>

Для «канонических» систем номиналов; в общем случае нет.

</details>

**6. Что даёт префиксность кода?**

<details><summary>Ответ</summary>

Однозначное декодирование без разделителей.

</details>

**7. Сложность Хаффмана?**

<details><summary>Ответ</summary>

`O(n log n)` по числу символов алфавита.

</details>

**8. Дейкстра жадный?**

<details><summary>Ответ</summary>

Да: окончательно принимает ближайшую вершину.

</details>

**9. Как минимизировать среднее время ожидания?**

<details><summary>Ответ</summary>

Выполнять короткие задачи первыми.

</details>

**10. Как быстро найти контрпример?**

<details><summary>Ответ</summary>

Случайные маленькие входы и сравнение с перебором.

</details>

## Шпаргалка

| Формулировка | С чего начать |
|---|---|
| максимум несовместимых | сортировать по концу |
| успеть к срокам | по дедлайну |
| объединять дешевле | куча, два минимальных |
| можно делить | по удельной ценности |

## Связанные материалы

- [Что делать с трудными задачами](../../../theory-of-computation/overview.ru.md)
- [Остовные деревья](../09-shortest-paths-and-mst/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 1951: DEFLATE](https://www.rfc-editor.org/rfc/rfc1951)
- [cp-algorithms: Scheduling jobs on one machine](https://cp-algorithms.com/schedules/schedule_one_machine.html)
