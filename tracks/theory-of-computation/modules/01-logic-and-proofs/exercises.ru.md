---
title: "Упражнения: логика и доказательства"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 01-logic-and-proofs
part: 1
tags: [logic, quantifiers, induction, loop-invariant, sat]
status: draft
updated: 2026-12-09
---

# Упражнения: логика и доказательства

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
from itertools import product

def implies(p, q):
    return (not p) or q
```

## 1. Отрицание импликации

Проверьте перебором, что `¬(p → q)` равносильно `p ∧ ¬q`.

<details><summary>Подсказка</summary>

Переберите четыре пары значений. См. [равносильности](basics.ru.md#равносильности).

</details>

<details><summary>Решение</summary>

```python
print(all((not implies(p, q)) == (p and not q) for p, q in product([False, True], repeat=2)))
```

```text
True
```

Импликация ложна ровно тогда, когда посылка истинна, а следствие ложно.

</details>

## 2. Порядок кванторов

На множестве `D = range(3)` и предикате `x != y` вычислите `∀x ∃y x≠y` и `∃y ∀x x≠y`. Объясните разницу.

<details><summary>Подсказка</summary>

`all(any(...))` и `any(all(...))`. См. [порядок кванторов](advanced.ru.md#порядок-кванторов).

</details>

<details><summary>Решение</summary>

```python
D = range(3)
print(all(any(x != y for y in D) for x in D), any(all(x != y for x in D) for y in D))
```

```text
True False
```

Для каждого `x` найдётся отличное от него `y`, но единого `y`, отличного от всех `x`, нет: среди `x` есть и сам `y`.

</details>

## 3. Индукция: сумма нечётных

Докажите по индукции, что `1 + 3 + … + (2n − 1) = n²`, и проверьте формулу на `n < 200`.

<details><summary>Подсказка</summary>

База `n = 0`; шаг: `n² + (2n + 1) = (n + 1)²`. См. [индукция](basics.ru.md#индукция).

</details>

<details><summary>Решение</summary>

База: при `n = 0` сумма пуста и равна `0 = 0²`.
Шаг: пусть верно для `n`. Тогда `1 + … + (2n−1) + (2n+1) = n² + 2n + 1 = (n+1)²`.

Контроль запуском (не доказательство):

```python
print(all(sum(2 * k - 1 for k in range(1, n + 1)) == n * n for n in range(0, 200)))
```

```text
True
```

</details>

## 4. Инвариант: быстрое возведение в степень

Для функции быстрого возведения в степень сформулируйте инвариант цикла и проверьте его утверждением `assert`.

<details><summary>Подсказка</summary>

Хранятся `result`, `base`, `exp`; инвариант — `result * base**exp == x**n`. См. [инварианты](advanced.ru.md#инварианты-и-корректность).

</details>

<details><summary>Решение</summary>

```python
def power(x, n):
    result, base, exp = 1, x, n
    while exp > 0:
        assert result * base ** exp == x ** n      # invariant
        if exp % 2 == 1:
            result *= base
        base *= base
        exp //= 2
    assert result == x ** n                        # invariant + exp == 0
    return result

print(power(3, 13), power(2, 0), power(5, 1))
```

```text
1594323 1 5
```

Перед циклом `1 · x^n = x^n`. Итерация сохраняет инвариант: при нечётном `exp` множитель переходит в `result`, при чётном `base²` в степени `exp/2` даёт ту же величину. Вариант `exp` строго убывает, при `exp = 0` инвариант даёт `result = x^n`.

</details>

## 5. «Ровно один» как КНФ

Запишите условие «ровно одна из трёх переменных истинна» в КНФ и найдите все подстановки перебором.

<details><summary>Подсказка</summary>

«Хотя бы одна»: `[1, 2, 3]`; «не больше одной»: попарные запреты `[-1, -2]`, `[-1, -3]`, `[-2, -3]`.

</details>

<details><summary>Решение</summary>

```python
cnf = [[1, 2, 3], [-1, -2], [-1, -3], [-2, -3]]
models = [v for v in product([False, True], repeat=3)
          if all(any(v[abs(l) - 1] == (l > 0) for l in c) for c in cnf)]
print(models)
```

```text
[(False, False, True), (False, True, False), (True, False, False)]
```

Ровно три подстановки: по одной на каждую истинную переменную.

</details>
