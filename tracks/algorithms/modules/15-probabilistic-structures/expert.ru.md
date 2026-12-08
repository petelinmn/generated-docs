---
title: "Вероятностные структуры и рандомизация: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Вероятностные структуры и рандомизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Двойное хеширование.** Вместо `k` независимых функций берут `h1 + i·h2` — на практике доля ошибок почти не меняется.

**MinHash.** Вероятность, что минимальные хеши двух множеств совпадут, равна их коэффициенту Жаккара. Длинные множества заменяются короткими подписями.

```python
from hashlib import blake2b

def signature(items, size=256):
    return [min(int.from_bytes(blake2b(x.encode(), digest_size=8, salt=i.to_bytes(16)).digest()) for x in items)
            for i in range(size)]

a = {f"w{i}" for i in range(0, 80)}
b = {f"w{i}" for i in range(40, 120)}
sa, sb = signature(a), signature(b)
estimate = sum(x == y for x, y in zip(sa, sb)) / len(sa)
print(round(len(a & b) / len(a | b), 3), abs(estimate - len(a & b) / len(a | b)) < 0.08)
```

```text
0.333 True
```

## Справочник

| Структура | Вопрос | Ошибка | Объединение | Удаление |
|---|---|---|---|---|
| фильтр Блума | есть ли элемент | ложные «да» | OR | нет |
| счётный Блум | то же | ложные «да» | сумма | да |
| cuckoo-фильтр | то же | ложные «да» | не простое | да |
| Count-Min | сколько раз | завышает | сумма | вычитанием |
| HyperLogLog | сколько уникальных | относительная ≈ `1.04/√m` | максимум | нет |
| MinHash | похожесть множеств | ≈ `1/√k` | минимум | нет |
| reservoir | равномерная выборка | выборочная | с весами по объёму | нет |

## Подвохи

### `hash()` строк меняется между запусками

```python
import os, subprocess, sys

def run(seed):
    env = dict(os.environ, PYTHONHASHSEED=str(seed))
    return subprocess.run([sys.executable, "-c", "print(hash('user-1'))"], capture_output=True, text=True, env=env).stdout

print(run(1) == run(1), run(1) == run(2))
```

```text
True False
```

Фильтр, сохранённый на диск с `hash()`, после перезапуска станет бесполезен.

### Переполненный фильтр

```python
from math import exp

def false_positive_rate(n, m=10_000, k=7):
    return (1 - exp(-k * n / m)) ** k

for n in (1000, 2000, 5000):
    print(n, round(false_positive_rate(n), 3))
```

```text
1000 0.008
2000 0.138
5000 0.807
```

### Наивное удаление ломает другие элементы

```python
bits = [0] * 8
positions = {"alice": [1, 4], "bob": [4, 6]}      # they share bit 4
for p in positions["alice"] + positions["bob"]:
    bits[p] = 1
for p in positions["alice"]:                       # naive delete
    bits[p] = 0
print(all(bits[p] for p in positions["bob"]))
```

```text
False
```

### Противник и хеши

Если входные данные выбирает атакующий, а функция известна, он может подбирать коллизии. Нужен хеш с секретным ключом.

## Компромиссы и альтернативы

- **Точность или память:** уменьшение ошибки HyperLogLog вдвое требует вчетверо больше регистров.
- **Блум или хеш-множество:** фильтр не хранит сами элементы — их нельзя перечислить.
- **Приближение или пакетный точный подсчёт:** для отчётов иногда проще посчитать точно позже.

## Вопросы с собеседований

**1. Бывают ли у фильтра Блума ложные «нет»?**

<details><summary>Ответ</summary>

Нет, пока из него не удаляют.

</details>

**2. Зачем базе данных фильтр Блума?**

<details><summary>Ответ</summary>

Не читать с диска файлы, где ключа точно нет.

</details>

**3. Почему Count-Min берёт минимум?**

<details><summary>Ответ</summary>

Каждая ячейка не меньше истинного значения.

</details>

**4. Сколько памяти нужно HyperLogLog?**

<details><summary>Ответ</summary>

Килобайты; в Redis — не больше 12 КБ при погрешности 0,81%.

</details>

**5. Как объединить подсчёт уникальных за два дня?**

<details><summary>Ответ</summary>

Взять максимум регистров, а не сложить оценки.

</details>

**6. Почему reservoir sampling равномерен?**

<details><summary>Ответ</summary>

Индукция: после `i` элементов каждый в выборке с вероятностью `k/i`.

</details>

**7. Как найти частые элементы в потоке?**

<details><summary>Ответ</summary>

Алгоритм Мисры — Гриса или Count-Min с кучей.

</details>

**8. Что такое коэффициент Жаккара?**

<details><summary>Ответ</summary>

Размер пересечения, делённый на размер объединения.

</details>

**9. Можно ли увеличить фильтр Блума?**

<details><summary>Ответ</summary>

Нет без исходных данных; добавляют новый фильтр (scalable Bloom).

</details>

**10. Когда приближение недопустимо?**

<details><summary>Ответ</summary>

Расчёты денег, авторизация, юридически значимый учёт.

</details>

## Шпаргалка

| Вопрос | Структура |
|---|---|
| видели ли это | Блум |
| сколько раз | Count-Min |
| сколько разных | HyperLogLog |
| насколько похожи | MinHash |
| дай выборку | reservoir |

## Связанные материалы

- [Вероятность](../../../theory-of-computation/overview.ru.md)
- [Запросы на отрезках](../14-range-queries/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Redis: HyperLogLog](https://redis.io/docs/latest/develop/data-types/probabilistic/hyperloglogs/)
- [Python: PYTHONHASHSEED](https://docs.python.org/3/using/cmdline.html#envvar-PYTHONHASHSEED)
