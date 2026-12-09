---
title: "Exercises: probabilistic and special types"
lang: en
track: redis
kind: module
doc: exercises
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geospatial, bloom-filter, top-k, t-digest]
status: draft
updated: 2026-12-09
---

# Exercises: probabilistic and special types

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md) (container `learn-redis`, client redis-py 8.x). Try on your own first; hints and solutions are under spoilers. Clear the database before starting: `r.flushall()`, only in the learning container.

Common setup:

```python
import redis
r = redis.Redis(decode_responses=True)
r.flushall()
```

## 1. Unique visitors per day

On Monday `u1`, `u2`, `u3` came, on Tuesday `u2`, `u3`, `u4`, `u5`. Count the unique visitors for each day and for the two days together, then save the union in `v:week`.

<details><summary>Hint</summary>

`PFADD`, `PFCOUNT` with several keys, `PFMERGE`. See the [basic theory](basics.en.md#hyperloglog-counting-unique-elements).

</details>

<details><summary>Solution</summary>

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

The overlap `u2`, `u3` was not counted twice: there are five unique visitors over two days, not seven.

</details>

## 2. Retention on bitmaps

On Monday users 1, 2, 3, 5 were active, on Tuesday 2, 3, 4, 6, 7. Find: how many were active on both days, how many on at least one, and who came on Tuesday for the first time (was not there on Monday).

<details><summary>Hint</summary>

`SETBIT`, `BITOP AND/OR/DIFF`, `BITCOUNT`, `BITRANGEINTARRAY`. See [analytics on bitmaps](advanced.en.md#analytics-on-bitmaps).

</details>

<details><summary>Solution</summary>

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

`BITOP DIFF new d:tue d:mon` keeps the bits that are present on Tuesday and absent on Monday. `BITRANGEINTARRAY` needs Redis 8.12; in older versions you can only get the count with `BITCOUNT`.

</details>

## 3. Nearest shops

Add to the geo index `shops` the cities Palermo (13.361389, 38.115556), Catania (15.087269, 37.502669) and Rome (12.4964, 41.9028). Find the shops within 250 km of the point (14, 38) in ascending order of distance, and the distance between Palermo and Catania.

<details><summary>Hint</summary>

`GEOADD`, `GEOSEARCH … BYRADIUS … ASC WITHDIST`, `GEODIST`. See the [geo index](advanced.en.md#geo-index-search-and-storing-the-result).

</details>

<details><summary>Solution</summary>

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

Rome did not fall within the radius: it is farther than 250 km from the search point.

</details>

## 4. A saturating counter

The key `q` holds a `u8` counter at offset 0. Write 200, add 100 with saturation, then add 1 in `FAIL` mode, then 10 in the default mode. Explain the results.

<details><summary>Hint</summary>

`BITFIELD … OVERFLOW SAT|FAIL|WRAP`. See [`BITFIELD`](advanced.en.md#bitfield-integers-inside-a-string).

</details>

<details><summary>Solution</summary>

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

`SET` returned the previous value (0). The sum 300 stopped at 255 (`SAT`). In `FAIL` mode, adding 1 to 255 was rejected (`nil`). The last call without `OVERFLOW` uses `WRAP`: 255 + 10 = 265, modulo 256 gives 9.

</details>

## 5. Filter, top and percentiles

a) Create a Bloom filter `seen` (error 0.01, capacity 1000, non-scaling), add `id0`–`id2` and check `id1`, `zzz`, then add `id1` again.
b) Create a Top-K of two elements, add `a a a a b b b c` and print the list with counts.
c) Create a t-digest, add the latencies 10, 12, 15, 20, 25, 30, 40, 50, 80, 200 and find the median, the 90th percentile and the fraction of values not greater than 30.

<details><summary>Hint</summary>

`r.bf()`, `r.topk()`, `r.tdigest()`. See [filters, counters, Top-K and t-digest](advanced.en.md#filters-frequency-counters-top-k-and-t-digest).

</details>

<details><summary>Solution</summary>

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

The repeated `BF.ADD` returned `False`: the element is possibly already there. This is not an error. The rare `c` did not make it into the Top-K list, and the median and p90 of the latencies are 30 and 200 ms.

</details>
