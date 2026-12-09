---
title: "Теория чисел: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 05-number-theory
part: 1
tags: [extended-euclid, modular-inverse, chinese-remainder-theorem, euler-totient, fermat-little-theorem, rsa]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Теория чисел: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Примеры запускались на Python 3.15.

## Расширенный алгоритм Евклида

Тождество Безу: для любых `a`, `b` существуют целые `x`, `y`, что `a·x + b·y = НОД(a, b)`. Расширенный алгоритм находит их, возвращаясь по шагам Евклида:

```python
import math

def egcd(a, b):
    if b == 0:
        return a, 1, 0
    g, x, y = egcd(b, a % b)
    return g, y, x - (a // b) * y

print(egcd(240, 46), 240 * (-9) + 46 * 47)
```

```text
(2, -9, 47) 2
```

## Обратный элемент по модулю

`x` — обратный к `a` по модулю `m` (`a·x ≡ 1`), если `a·x + m·y = 1`. Значит, обратный существует тогда и только тогда, когда `НОД(a, m) = 1`, а `x` — коэффициент из расширенного алгоритма. Начиная с Python 3.8 его считает `pow(a, -1, m)`:

```python
print(pow(7, -1, 26), (7 * pow(7, -1, 26)) % 26)
try:
    pow(6, -1, 9)
except ValueError as e:
    print("ValueError:", e)
```

```text
15 1
ValueError: base is not invertible for the given modulus
```

`7·15 = 105 = 4·26 + 1`. Для `6` по модулю `9` обратного нет: `НОД(6, 9) = 3`.

## Линейные сравнения

Уравнение `a·x ≡ b (mod m)`: пусть `g = НОД(a, m)`. Решений нет, если `g ∤ b`; иначе их ровно `g` штук по модулю `m`. Делим всё на `g` и умножаем на обратный:

```python
def solve_lin(a, b, m):
    g = math.gcd(a, m)
    if b % g:
        return []
    a2, b2, m2 = a // g, b // g, m // g
    x0 = (b2 * pow(a2, -1, m2)) % m2
    return [x0 + k * m2 for k in range(g)]

print(solve_lin(14, 30, 100), solve_lin(4, 3, 8))
print([x for x in range(100) if 14 * x % 100 == 30])
```

```text
[45, 95] []
[45, 95]
```

Перебор подтверждает: `14·45 = 630` и `14·95 = 1330` оканчиваются на 30. А `4x ≡ 3 (mod 8)` решений не имеет: левая часть чётна, правая нечётна.

## Китайская теорема об остатках

Если модули `m₁, …, mₖ` попарно взаимно просты, то система `x ≡ rᵢ (mod mᵢ)` имеет единственное решение по модулю `M = m₁·…·mₖ`. Строим его как сумму `rᵢ·Mᵢ·(Mᵢ⁻¹ mod mᵢ)`, где `Mᵢ = M/mᵢ`:

```python
def crt(rs, ms):
    M = math.prod(ms)
    x = 0
    for r, m in zip(rs, ms):
        Mi = M // m
        x += r * Mi * pow(Mi, -1, m)
    return x % M, M

print(crt([2, 3, 2], [3, 5, 7]))
```

```text
(23, 105)
```

Это знаменитая задача Сунь-цзы: число, дающее остаток 2 при делении на 3, 3 на 5 и 2 на 7, равно 23. На практике CRT ускоряет RSA: вычисления идут по модулям `p` и `q` отдельно.

## Функция Эйлера

`φ(n)` — количество чисел от 1 до `n`, взаимно простых с `n`. Для простого `p`: `φ(p) = p − 1`. Для `n = p^k`: `φ = p^k − p^(k−1)`. Она мультипликативна: `φ(ab) = φ(a)·φ(b)` при `НОД(a, b) = 1`.

```python
def phi(n):
    return sum(1 for k in range(1, n + 1) if math.gcd(k, n) == 1)

print([phi(n) for n in (1, 7, 12, 15, 36)])
```

```text
[1, 6, 4, 8, 12]
```

Проверка: `φ(12) = φ(4)·φ(3) = 2·2 = 4`, `φ(15) = 2·4 = 8`, `φ(36) = φ(4)·φ(9) = 2·6 = 12`.

## Малая теорема Ферма и теорема Эйлера

**Ферма:** если `p` простое и `p ∤ a`, то `aᵖ⁻¹ ≡ 1 (mod p)`. **Эйлер** обобщает её: если `НОД(a, n) = 1`, то `a^φ(n) ≡ 1 (mod n)`.

```python
p = 101
print(all(pow(a, p - 1, p) == 1 for a in range(1, p)))
print(all(pow(a, phi(36), 36) == 1 for a in range(1, 36) if math.gcd(a, 36) == 1))
```

```text
True
True
```

Следствие: `a⁻¹ ≡ a^(p−2) (mod p)` для простого `p`, а показатели можно приводить по модулю `p − 1` (или `φ(n)`).

## RSA в миниатюре

Выберите простые `p`, `q`, `n = p·q`, `φ = (p−1)(q−1)`, открытый показатель `e` с `НОД(e, φ) = 1` и закрытый `d = e⁻¹ mod φ`. Шифрование — `c = mᵉ mod n`, расшифровка — `cᵈ mod n`. Корректность следует из теоремы Эйлера: `eᵈ ≡ 1 (mod φ)`.

```python
p, q = 61, 53
n = p * q
ph = (p - 1) * (q - 1)
e = 17
d = pow(e, -1, ph)
msg = 65
c = pow(msg, e, n)
print(n, ph, d, c, pow(c, d, n))
```

```text
3233 3120 2753 2790 65
```

> **Важно:** это учебная модель. Настоящий RSA использует простые по 1024+ бит, дополнение (OAEP/PSS) и проверенные библиотеки — см. [асимметричное шифрование](../../../cryptography/modules/05-asymmetric-encryption/overview.ru.md). «Голый» RSA небезопасен.

## Частые ошибки

- ❌ Искать обратный элемент, не проверив `НОД(a, m) = 1` → ✅ иначе `ValueError`.
- ❌ Применять CRT с модулями, у которых есть общие делители → ✅ нужна попарная взаимная простота.
- ❌ Применять малую теорему Ферма к составному модулю → ✅ для составного нужна теорема Эйлера (и она работает только при `НОД(a, n) = 1`).
- ❌ Шифровать «голым» RSA сообщение, которое длиннее или равно `n` → ✅ сообщение должно быть меньше модуля.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Криптография: асимметричное шифрование](../../../cryptography/modules/05-asymmetric-encryption/overview.ru.md), [цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md), [обмен ключами](../../../cryptography/modules/07-key-exchange/overview.ru.md).

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: встроенная `pow` (обратный элемент, версия 3.8+)](https://docs.python.org/3/library/functions.html#pow), [`math.prod`](https://docs.python.org/3/library/math.html#math.prod)
- [Wikipedia: Chinese remainder theorem](https://en.wikipedia.org/wiki/Chinese_remainder_theorem), [Euler's totient function](https://en.wikipedia.org/wiki/Euler%27s_totient_function), [RSA (cryptosystem)](https://en.wikipedia.org/wiki/RSA_cryptosystem)
