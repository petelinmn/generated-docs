---
title: "Упражнения: теория чисел"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 05-number-theory
part: 2
tags: [number-theory, gcd, sieve, modular-inverse, chinese-remainder-theorem, rsa]
status: draft
updated: 2026-12-09
---

# Упражнения: теория чисел

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
import math
```

## 1. Два автобуса

Автобусы выходят из парка каждые 12 и 18 минут и в 8:00 отправляются одновременно. Через сколько минут они снова встретятся?

<details><summary>Подсказка</summary>

Это наименьшее общее кратное. См. [НОД и алгоритм Евклида](basics.ru.md#нод-и-алгоритм-евклида).
</details>

<details><summary>Решение</summary>

```python
print(math.lcm(12, 18))
```

```text
36
```
</details>

## 2. Простые до 1000 и гипотеза Гольдбаха

Сколько простых чисел меньше или равно 1000? Проверьте, что каждое чётное число от 4 до 100 — сумма двух простых.

<details><summary>Подсказка</summary>

Решето Эратосфена возвращает список флагов; для проверки суммы переберите первое слагаемое `p ≤ n/2`. См. [простые числа](basics.ru.md#простые-числа).
</details>

<details><summary>Решение</summary>

```python
def sieve(n):
    s = [True] * (n + 1)
    s[0:2] = [False, False]
    for i in range(2, math.isqrt(n) + 1):
        if s[i]:
            for j in range(i * i, n + 1, i):
                s[j] = False
    return s

print(sum(sieve(1000)))
S = sieve(100)
print(all(any(S[p] and S[n - p] for p in range(2, n // 2 + 1)) for n in range(4, 101, 2)))
```

```text
168
True
```

Гипотеза Гольдбаха для всех чётных чисел не доказана; проверка до 100 — лишь пример.
</details>

## 3. Линейное сравнение

Решите `7x ≡ 3 (mod 26)`.

<details><summary>Подсказка</summary>

`НОД(7, 26) = 1`, значит, обратный существует: `x ≡ 3·7⁻¹`. См. [обратный элемент](advanced.ru.md#обратный-элемент-по-модулю).
</details>

<details><summary>Решение</summary>

```python
x = pow(7, -1, 26) * 3 % 26
print(x, 7 * x % 26)
```

```text
19 3
```
</details>

## 4. Китайская теорема

Найдите наименьшее `x ≥ 0`: `x ≡ 1 (mod 4)`, `x ≡ 2 (mod 5)`, `x ≡ 3 (mod 7)`.

<details><summary>Подсказка</summary>

Модули попарно взаимно просты, `M = 140`. См. [китайская теорема](advanced.ru.md#китайская-теорема-об-остатках).
</details>

<details><summary>Решение</summary>

```python
def crt(rs, ms):
    M = math.prod(ms)
    x = 0
    for r, m in zip(rs, ms):
        Mi = M // m
        x += r * Mi * pow(Mi, -1, m)
    return x % M, M

x, M = crt([1, 2, 3], [4, 5, 7])
print(x, M, x % 4, x % 5, x % 7)
```

```text
17 140 1 2 3
```
</details>

## 5. Учебный RSA

Возьмите `p = 11`, `q = 13`, `e = 7`. Найдите `n`, `φ(n)`, `d`; зашифруйте и расшифруйте сообщение 42. Что произойдёт с сообщением 150?

<details><summary>Подсказка</summary>

`d = e⁻¹ mod φ(n)`. Сообщение должно быть меньше `n`. См. [RSA в миниатюре](advanced.ru.md#rsa-в-миниатюре).
</details>

<details><summary>Решение</summary>

```python
p, q, e = 11, 13, 7
n, ph = p * q, (p - 1) * (q - 1)
d = pow(e, -1, ph)
print(n, ph, d)
c = pow(42, e, n)
print(c, pow(c, d, n))
print(pow(pow(150, e, n), d, n))
```

```text
143 120 103
81 42
7
```

Сообщение 150 ≥ `n = 143`, поэтому расшифровка даёт `150 mod 143 = 7`.
</details>
