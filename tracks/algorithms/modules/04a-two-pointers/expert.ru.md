---
title: "Два указателя и скользящее окно: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Два указателя и скользящее окно: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом: почему это корректно

Оба приёма — отсечение пространства поиска. Встречные указатели просматривают таблицу пар и на каждом шаге вычёркивают строку или столбец. Переменное окно опирается на то, что оптимальная левая граница не убывает с ростом правой.

## Справочник шаблонов

| Шаблон | Условие применимости | Время |
|---|---|---|
| встречные | сортировка или симметрия | O(n) |
| чтение/запись | фильтрация на месте | O(n) |
| быстрый/медленный | циклы в [списках](../02-arrays-and-linked-lists/overview.ru.md) | O(n) |
| слияние двух последовательностей | обе отсортированы | O(n+m) |
| фиксированное окно | обратимое обновление | O(n) |
| переменное окно | монотонное условие | O(n) |
| префиксы + словарь | сумма равна X | O(n) |
| монотонная очередь | максимум/минимум окна | O(n) |

## Три суммы

```python
def three_sum(values: list[int]) -> list[tuple[int, int, int]]:
    values = sorted(values)
    out = []
    for i, a in enumerate(values):
        if i and a == values[i - 1]:
            continue
        left, right = i + 1, len(values) - 1
        while left < right:
            s = a + values[left] + values[right]
            if s < 0:
                left += 1
            elif s > 0:
                right -= 1
            else:
                out.append((a, values[left], values[right]))
                left += 1
                while left < right and values[left] == values[left - 1]:
                    left += 1
    return out


print(three_sum([-1, 0, 1, 2, -1, -4]))
```

```text
[(-1, -1, 2), (-1, 0, 1)]
```

O(n²): внешний цикл и встречные указатели; повторы пропускаются в двух местах.

## Минимальное окно с нужными буквами

```python
def min_window(text: str, need: str) -> str:
    from collections import Counter
    missing, want = len(need), Counter(need)
    left = 0
    best = (0, len(text) + 1)
    for right, ch in enumerate(text):
        if want[ch] > 0:
            missing -= 1
        want[ch] -= 1
        while missing == 0:
            if right - left + 1 < best[1] - best[0]:
                best = (left, right + 1)
            want[text[left]] += 1
            if want[text[left]] > 0:
                missing += 1
            left += 1
    return "" if best[1] > len(text) else text[best[0]:best[1]]


print(repr(min_window("ADOBECODEBANC", "ABC")), repr(min_window("a", "aa")))
```

```text
'BANC' ''
```

Отрицательное значение в `want` означает «лишние» буквы в окне.

## Подвохи

- «Не больше K различных» решается окном, «ровно K» — разностью `atMost(K) - atMost(K-1)`.
- Число отрезков может быть квадратичным, но считается за O(n): прибавляют `right - left + 1`.
- Суммы с `float` при вычитании накапливают погрешность — деньги храните в целых.

## Компромиссы и альтернативы

Окно не требует памяти, но нуждается в монотонности; префиксы универсальнее; дерево отрезков отвечает на произвольные запросы с обновлениями за O(log n).

## Вопросы с собеседований

**1. Почему переменное окно O(n)?**

<details><summary>Ответ</summary>

Каждая граница двигается вперёд не более n раз.

</details>

**2. Когда окно неприменимо?**

<details><summary>Ответ</summary>

Когда расширение не меняет условие монотонно.

</details>

**3. Пара с суммой без сортировки?**

<details><summary>Ответ</summary>

Хеш-таблица, O(n) памяти.

</details>

**4. Как найти цикл в списке?**

<details><summary>Ответ</summary>

Быстрый и медленный указатели.

</details>

**5. Зачем `seen = {0: 1}`?**

<details><summary>Ответ</summary>

Чтобы учесть отрезки от начала.

</details>

**6. Что хранит монотонная очередь?**

<details><summary>Ответ</summary>

Индексы кандидатов по убыванию значений.

</details>

**7. Сложность трёх сумм?**

<details><summary>Ответ</summary>

O(n²).

</details>

**8. Как считать «ровно K»?**

<details><summary>Ответ</summary>

Разностью двух «не больше».

</details>

**9. Что такое инвариант окна?**

<details><summary>Ответ</summary>

Свойство, истинное после каждого шага.

</details>

**10. Как проверить решение?**

<details><summary>Ответ</summary>

Сравнить с перебором на случайных данных.

</details>

## Шпаргалка

- Отсортировано + пара → встречные.
- Отрезок k → фиксированное окно.
- Отрицательные → префиксы.

## Связанные материалы

- [Запросы на отрезках](../14-range-queries/expert.ru.md)

## Источники

- [Python: collections](https://docs.python.org/3/library/collections.html)
