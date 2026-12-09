---
title: "Комбинаторика и вероятность: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, inclusion-exclusion, derangements, bayes, monty-hall, expectation, variance, birthday-paradox]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Комбинаторика и вероятность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~5 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+). Импорты и функция `P` — из [базового уровня](basics.ru.md#вероятность).

## Перестановки с повторами

Слово из `n` букв, где буква повторяется `k₁, k₂, …` раз, имеет `n! / (k₁! k₂! …)` различных перестановок.

```python
from collections import Counter
w = "MISSISSIPPI"
cnt = math.factorial(len(w))
for c in Counter(w).values():
    cnt //= math.factorial(c)
print(cnt, len(set(itertools.permutations("AABB"))), math.factorial(4) // (math.factorial(2) ** 2))
```

```text
34650 6 6
```

У «MISSISSIPPI» 34 650 разных перестановок; у «AABB» — шесть, как и по формуле `4!/(2!·2!)`.

## «Звёзды и перегородки»

Сколько способов выбрать неотрицательные целые `x₁ + x₂ + x₃ = 5`? Расставляем 5 «звёзд» и 2 перегородки: выбираем места для перегородок — `C(5 + 3 − 1, 3 − 1)`.

```python
sol = sum(1 for t in itertools.product(range(6), repeat=3) if sum(t) == 5)
print(sol, math.comb(5 + 3 - 1, 3 - 1))
```

```text
21 21
```

В общем виде: решений `x₁ + … + x_m = n` в неотрицательных целых — `C(n + m − 1, m − 1)`.

## Включения-исключения

Число элементов объединения: `|A ∪ B ∪ C| = Σ|A| − Σ|A ∩ B| + |A ∩ B ∩ C|`. Сколько чисел от 1 до 100 делятся на 2, 3 или 5?

```python
print(sum(1 for n in range(1, 101) if n % 2 == 0 or n % 3 == 0 or n % 5 == 0), 50 + 33 + 20 - 16 - 10 - 6 + 3)
```

```text
74 74
```

**Беспорядок** (derangement) — перестановка без неподвижных точек. Их число `D(n) = Σ (−1)ᵏ n!/k!`:

```python
def der(n):
    return sum((-1) ** k * math.factorial(n) // math.factorial(k) for k in range(n + 1))

print([der(n) for n in range(0, 8)], sum(1 for p in itertools.permutations(range(5)) if all(p[i] != i for i in range(5))))
print(float(F(der(10), math.factorial(10))), 1 / math.e)
```

```text
[1, 0, 1, 2, 9, 44, 265, 1854] 44
0.3678794642857143 0.36787944117144233
```

Для `n = 5` формула даёт 44 и перебор подтверждает. Доля беспорядков быстро приближается к `1/e ≈ 0,3679`.

## Обобщённый принцип Дирихле

Если `n` предметов лежат в `m` ящиках, в каком-то не меньше `⌈n/m⌉` предметов: 367 человек и 366 возможных дат рождения — минимум `⌈367/366⌉ = 2` в одной; 100 человек и 12 месяцев — минимум `⌈100/12⌉ = 9` родились в одном месяце.

## Формула Байеса

`P(A|B) = P(B|A)·P(A) / P(B)`, где `P(B) = P(B|A)P(A) + P(B|¬A)P(¬A)`. Редкая болезнь (1%), тест выявляет больных в 95% случаев и ошибочно срабатывает у здоровых в 5%:

```python
prev = F(1, 100); sens = F(95, 100); fp = F(5, 100)
post = sens * prev / (sens * prev + fp * (1 - prev))
print(post, float(post))
```

```text
19/118 0.16101694915254236
```

После положительного теста вероятность болезни — всего около 16%, потому что здоровых гораздо больше. Типичная ошибка — путать `P(тест+ | болен)` и `P(болен | тест+)`.

## Задача Монти Холла

Три двери, за одной приз. Вы выбрали дверь, ведущий (знает, где приз) открыл другую дверь без приза. Менять ли выбор? Точный подсчёт по всем исходам:

```python
def monty(switch):
    win = 0
    for car in range(3):
        for pick in range(3):
            opts = [d for d in range(3) if d != pick and d != car]
            for host in opts:
                w = F(1, 3) * F(1, 3) * F(1, len(opts))
                final = pick if not switch else next(d for d in range(3) if d not in (pick, host))
                if final == car:
                    win += w
    return win

print(monty(False), monty(True))
```

```text
1/3 2/3
```

Смена выбора выигрывает в `2/3` случаев: ведущий добавляет информацию, открывая пустую дверь.

## Линейность матожидания

`E[X + Y] = E[X] + E[Y]` **всегда**, даже если `X` и `Y` зависимы. Пример: сколько в среднем неподвижных точек у случайной перестановки? Каждая позиция — неподвижная с вероятностью `1/n`, итого `n · 1/n = 1`:

```python
perms = list(itertools.permutations(range(6)))
print(F(sum(sum(1 for i in range(6) if p[i] == i) for p in perms), len(perms)))
```

```text
1
```

Среднее число неподвижных точек — 1, независимо от `n`.

## Дисперсия

`Var(X) = E[(X − E[X])²]` — мера разброса. Для кубика:

```python
E = F(7, 2)
V = sum(F((k - E) ** 2, 6) for k in range(1, 7))
print(V, float(V))
```

```text
35/12 2.9166666666666665
```

## Парадокс дней рождения

Вероятность хотя бы одного совпадения среди `n` людей: `1 − (365/365)(364/365)…((365−n+1)/365)`.

```python
def birthday(n, d=365):
    p = F(1)
    for i in range(n):
        p *= F(d - i, d)
    return 1 - p

print([(n, round(float(birthday(n)), 4)) for n in (10, 22, 23, 30, 50, 70)])
print(next(n for n in range(1, 400) if birthday(n) > F(1, 2)))
```

```text
[(10, 0.1169), (22, 0.4757), (23, 0.5073), (30, 0.7063), (50, 0.9704), (70, 0.9992)]
23
```

Уже при 23 людях вероятность больше 1/2. Для хешей с `d` возможными значениями коллизия ожидается при `n ≈ √(2·d·ln 2)` значений.

## Время ожидания

Число бросков монеты до первого орла: `E = Σ k/2ᵏ = 2`. Коллекционер купонов: чтобы собрать все 6 разных, в среднем нужно `6·(1 + 1/2 + … + 1/6) = 14,7` покупки.

```python
print(float(sum(F(k, 2 ** k) for k in range(1, 60))))
print(float(6 * sum(F(1, k) for k in range(1, 7))))
```

```text
2.0
14.7
```

## Числа Каталана и Белла

Числа Каталана `C(2n, n)/(n+1)` считают правильные скобочные последовательности и бинарные деревья; числа Белла считают разбиения множества.

```python
print([math.comb(2 * n, n) // (n + 1) for n in range(8)])
def partitions(s):
    if not s:
        yield []; return
    f, *rest = s
    for p in partitions(rest):
        yield [[f]] + p
        for i in range(len(p)):
            yield p[:i] + [[f] + p[i]] + p[i + 1:]
print([sum(1 for _ in partitions(list(range(n)))) for n in range(0, 7)])
```

```text
[1, 1, 2, 5, 14, 42, 132, 429]
[1, 1, 2, 5, 15, 52, 203]
```

## Лучшие практики

- ✅ Проверяйте формулу перебором на малом `n`.
- ✅ Для вероятностей используйте `Fraction`, пока числа малы.
- ✅ Чётко формулируйте пространство исходов до подсчёта.
- ✅ Для среднего применяйте линейность матожидания: она не требует независимости.

## Частые ошибки

- ❌ Применять формулу для различимых предметов к одинаковым → ✅ делите на `k!` для повторов.
- ❌ Путать `P(A|B)` и `P(B|A)` → ✅ формула Байеса.
- ❌ Считать независимость там, где её нет → ✅ проверяйте `P(A∩B) = P(A)P(B)`.
- ❌ Складывать матожидания только для независимых → ✅ линейность работает всегда, а вот дисперсия складывается для независимых.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Алгоритмы: вероятностные структуры](../../../algorithms/modules/15-probabilistic-structures/overview.ru.md) — Bloom-фильтры и коллизии; [04 · Теория графов](../04-graph-theory/overview.ru.md) — деревья и числа Каталана.

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Birthday problem](https://en.wikipedia.org/wiki/Birthday_problem), [Monty Hall problem](https://en.wikipedia.org/wiki/Monty_Hall_problem), [Derangement](https://en.wikipedia.org/wiki/Derangement)
