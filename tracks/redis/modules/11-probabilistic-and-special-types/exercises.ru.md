---
title: "Упражнения: вероятностные и специальные типы"
lang: ru
track: redis
kind: module
doc: exercises
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geospatial, bloom-filter, top-k, t-digest]
status: draft
updated: 2026-12-09
---

# Упражнения: вероятностные и специальные типы

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md) (контейнер `learn-redis`, клиент redis-py 8.x). Сначала попробуйте сами; подсказки и решения — под спойлерами. Перед началом очистите базу: `r.flushall()` — только в учебном контейнере.

Общая заготовка:

```python
import redis
r = redis.Redis(decode_responses=True)
r.flushall()
```

## 1. Уникальные посетители по дням

В понедельник пришли `u1`, `u2`, `u3`, во вторник — `u2`, `u3`, `u4`, `u5`. Посчитайте уникальных за каждый день и за два дня вместе, затем сохраните объединение в `v:week`.

<details><summary>Подсказка</summary>

`PFADD`, `PFCOUNT` с несколькими ключами, `PFMERGE`. См. [базовую теорию](basics.ru.md#hyperloglog-счёт-уникальных).

</details>

<details><summary>Решение</summary>

```python
r.pfadd("v:mon", "u1", "u2", "u3")
r.pfadd("v:tue", "u2", "u3", "u4", "u5")
print(r.pfcount("v:mon"), r.pfcount("v:tue"), r.pfcount("v:mon", "v:tue"))
r.pfmerge("v:week", "v:mon", "v:tue")
print(r.pfcount("v:week"))
```

```text
3 4 5
5
```

Пересечение `u2`, `u3` не посчитано дважды: уникальных за два дня пять, а не семь.

</details>

## 2. Удержание на битовых картах

Активными в понедельник были пользователи 1, 2, 3, 5, во вторник — 2, 3, 4, 6, 7. Найдите: сколько было активно в оба дня, сколько хотя бы в один и кто пришёл во вторник впервые (не был в понедельник).

<details><summary>Подсказка</summary>

`SETBIT`, `BITOP AND/OR/DIFF`, `BITCOUNT`, `BITRANGEINTARRAY`. См. [аналитику на битовых картах](advanced.ru.md#аналитика-на-битовых-картах).

</details>

<details><summary>Решение</summary>

```python
for u in (1, 2, 3, 5): r.setbit("d:mon", u, 1)
for u in (2, 3, 4, 6, 7): r.setbit("d:tue", u, 1)
r.bitop("AND", "both", "d:mon", "d:tue")
r.bitop("OR", "any", "d:mon", "d:tue")
r.bitop("DIFF", "new", "d:tue", "d:mon")
print(r.bitcount("both"), r.bitcount("any"))
print(r.execute_command("BITRANGEINTARRAY", "both", 0, -1, "BIT"))
print(r.execute_command("BITRANGEINTARRAY", "new", 0, -1, "BIT"))
```

```text
2 7
[2, 3]
[4, 6, 7]
```

`BITOP DIFF new d:tue d:mon` оставляет биты, которые есть во вторник и отсутствуют в понедельник. `BITRANGEINTARRAY` требует Redis 8.12; в более старых версиях число можно получить только `BITCOUNT`.

</details>

## 3. Ближайшие магазины

Добавьте в гео-индекс `shops` города Palermo (13.361389, 38.115556), Catania (15.087269, 37.502669) и Rome (12.4964, 41.9028). Найдите магазины в радиусе 250 км от точки (14, 38) по возрастанию расстояния и расстояние между Palermo и Catania.

<details><summary>Подсказка</summary>

`GEOADD`, `GEOSEARCH … BYRADIUS … ASC WITHDIST`, `GEODIST`. См. [гео-индекс](advanced.ru.md#гео-индекс-поиск-и-сохранение-результата).

</details>

<details><summary>Решение</summary>

```python
r.geoadd("shops", (13.361389, 38.115556, "Palermo",
                   15.087269, 37.502669, "Catania",
                   12.4964, 41.9028, "Rome"))
print(r.geosearch("shops", longitude=14, latitude=38, radius=250,
                  unit="km", sort="ASC", withdist=True))
print(r.geodist("shops", "Palermo", "Catania", "km"))
```

```text
[['Palermo', 57.3862], ['Catania', 110.4651]]
166.2742
```

Рим в радиус не попал: он дальше 250 км от точки поиска.

</details>

## 4. Счётчик с насыщением

В ключе `q` хранится `u8`-счётчик по смещению 0. Запишите 200, прибавьте 100 с насыщением, затем прибавьте 1 в режиме `FAIL`, затем 10 в режиме по умолчанию. Объясните результаты.

<details><summary>Подсказка</summary>

`BITFIELD … OVERFLOW SAT|FAIL|WRAP`. См. [`BITFIELD`](advanced.ru.md#bitfield-целые-числа-внутри-строки).

</details>

<details><summary>Решение</summary>

```python
print(r.execute_command("BITFIELD", "q", "SET", "u8", 0, 200))
print(r.execute_command("BITFIELD", "q", "OVERFLOW", "SAT", "INCRBY", "u8", 0, 100))
print(r.execute_command("BITFIELD", "q", "OVERFLOW", "FAIL", "INCRBY", "u8", 0, 1))
print(r.execute_command("BITFIELD", "q", "INCRBY", "u8", 0, 10))
```

```text
[0]
[255]
[None]
[9]
```

`SET` вернул прежнее значение (0). Сумма 300 упёрлась в 255 (`SAT`). В режиме `FAIL` прибавление 1 к 255 отклонено (`nil`). Последний вызов без `OVERFLOW` использует `WRAP`: 255 + 10 = 265, по модулю 256 получается 9.

</details>

## 5. Фильтр, топ и процентили

а) Создайте фильтр Блума `seen` (ошибка 0,01, ёмкость 1000, без расширения), добавьте `id0`–`id2` и проверьте `id1`, `zzz`, а затем повторно добавьте `id1`.
б) Создайте Top-K на два элемента, добавьте `a a a a b b b c` и выведите список со счётом.
в) Создайте t-digest, добавьте задержки 10, 12, 15, 20, 25, 30, 40, 50, 80, 200 и найдите медиану, 90-й процентиль и долю значений не больше 30.

<details><summary>Подсказка</summary>

`r.bf()`, `r.topk()`, `r.tdigest()`. См. [фильтры, счётчики, Top-K и t-digest](advanced.ru.md#фильтры-счётчики-частот-top-k-и-t-digest).

</details>

<details><summary>Решение</summary>

```python
bf = r.bf(); bf.create("seen", 0.01, 1000, noScale=True)
print([bf.add("seen", f"id{i}") for i in range(3)],
      bf.exists("seen", "id1"), bf.exists("seen", "zzz"), bf.add("seen", "id1"))

tk = r.topk(); tk.reserve("top", 2, 50, 3, 0.9)
for w in "a a a a b b b c".split():
    tk.add("top", w)
print(tk.list("top", withcount=True))

td = r.tdigest(); td.create("l")
td.add("l", [10, 12, 15, 20, 25, 30, 40, 50, 80, 200])
print(td.quantile("l", 0.5, 0.9), td.cdf("l", 30))
```

```text
[True, True, True] True False False
['a', 4, 'b', 3]
[30.0, 200.0] [0.55]
```

Повторное `BF.ADD` вернуло `False`: элемент уже, возможно, есть. Это не ошибка. Редкий `c` в Top-K не попал в список, а медиана и p90 задержек — 30 и 200 мс.

</details>
