---
title: "Упражнения: комбинаторика и вероятность"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, probability, bayes, birthday-paradox, expectation]
status: draft
updated: 2026-12-09
---

# Упражнения: комбинаторика и вероятность

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
import math, itertools
from fractions import Fraction as F
```

## 1. Флеш в покере

Сколько пятикарточных рук из колоды в 52 карты — флеш (все карты одной масти, любые)? Какова вероятность?

<details><summary>Подсказка</summary>

Выберите масть (4 способа) и 5 карт из 13. См. [сочетания](basics.ru.md#перестановки-размещения-сочетания).

</details>

<details><summary>Решение</summary>

```python
flush = 4 * math.comb(13, 5)
print(flush, math.comb(52, 5), F(flush, math.comb(52, 5)), round(float(F(flush, math.comb(52, 5))), 5))
```

```text
5148 2598960 33/16660 0.00198
```

Здесь учтены и стрит-флеши: условие — только одинаковая масть.

</details>

## 2. Включения-исключения

Сколько чисел от 1 до 100 делятся хотя бы на одно из 2, 3, 5? Проверьте формулу перебором.

<details><summary>Подсказка</summary>

`50 + 33 + 20 − 16 − 10 − 6 + 3`. См. [включения-исключения](advanced.ru.md#включения-исключения).

</details>

<details><summary>Решение</summary>

```python
print(sum(1 for n in range(1, 101) if n % 2 == 0 or n % 3 == 0 or n % 5 == 0))
print(50 + 33 + 20 - 16 - 10 - 6 + 3)
```

```text
74
74
```

</details>

## 3. Байес: спам-фильтр

20% писем — спам. Слово встречается в 60% спама и в 5% обычных писем. Какова вероятность спама, если слово есть?

<details><summary>Подсказка</summary>

`P(спам|слово) = P(слово|спам)P(спам)/P(слово)`. См. [формулу Байеса](advanced.ru.md#формула-байеса).

</details>

<details><summary>Решение</summary>

```python
spam, w_spam, w_ham = F(1, 5), F(3, 5), F(1, 20)
print(spam * w_spam / (spam * w_spam + (1 - spam) * w_ham))
```

```text
3/4
```

</details>

## 4. Коллизии в таблице из 1000 ячеек

При каком наименьшем числе ключей вероятность хотя бы одной коллизии в таблице из 1000 ячеек (равновероятное размещение) превысит 1/2?

<details><summary>Подсказка</summary>

`1 − (d/d)((d−1)/d)…`; сравните с `√(2·1000·ln 2) ≈ 37,2`. См. [парадокс дней рождения](advanced.ru.md#парадокс-дней-рождения).

</details>

<details><summary>Решение</summary>

```python
def birthday(n, d):
    p = F(1)
    for i in range(n):
        p *= F(d - i, d)
    return 1 - p

print(next(n for n in range(1, 2000) if birthday(n, 1000) > F(1, 2)))
```

```text
38
```

Уже при 38 ключах коллизия более вероятна, чем нет.

</details>

## 5. Линейность матожидания

Найдите перебором среднее число орлов в 10 бросках и матожидание максимума двух кубиков.

<details><summary>Подсказка</summary>

Переберите `itertools.product((0, 1), repeat=10)`; максимум — по 36 парам. См. [линейность](advanced.ru.md#линейность-матожидания).

</details>

<details><summary>Решение</summary>

```python
heads = F(sum(sum(s) for s in itertools.product((0, 1), repeat=10)), 2 ** 10)
print(heads)
print(F(sum(max(a, b) for a in range(1, 7) for b in range(1, 7)), 36))
```

```text
5
161/36
```

Орлов в среднем `10 · 1/2 = 5`, как и даёт линейность. Максимум нелинеен: ответ `161/36 ≈ 4,47`, а не сумма средних.

</details>
