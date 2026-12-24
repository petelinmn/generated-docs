---
title: "Вероятностные структуры и рандомизация: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Вероятностные структуры и рандомизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хеш-таблицы](../03-stacks-queues-hash-tables/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Хеш-таблицы](../03-stacks-queues-hash-tables/basics.ru.md) отвечают на «есть ли элемент» точно, но хранят сами элементы. Когда их миллионы, память становится проблемой. Вероятностные структуры меняют точность на компактность. К концу модуля читатель умеет:

- объяснить, как устроен фильтр Блума и почему у него нет ложноотрицательных ответов;
- поставить фильтр перед дорогой проверкой (база, диск, сеть);
- рассчитать размер фильтра по числу элементов и допустимой доле ошибок.

## Модель: список подозреваемых по отпечаткам

Охранник не хранит фотографии всех посетителей, а проверяет несколько характерных признаков. Если хоть один признак не сошёлся — человека точно нет в списке. Если все сошлись — возможно, это он, а возможно, совпадение, и нужна проверка по документам. **Фильтр Блума (Bloom filter)** — массив из `m` бит и `k` хеш-функций: добавление ставит `k` битов, проверка читает те же `k`. Ответ «нет» точен; «да» может быть **ложноположительным** (false positive). Удалить элемент нельзя: бит могли выставить другие.

```mermaid
flowchart LR
  I[item] --> H["k hashes"]
  H --> B["bits in an array of m"]
  B --> Q{"all bits set?"}
  Q -- no --> N["definitely absent"]
  Q -- yes --> M["possibly present: check the source"]
```

## Зачем это нужно

Точное множество всех увиденных значений растёт вместе с потоком: сто тысяч коротких строк — уже мегабайты.

```python
import sys

items = {f"user-{i}" for i in range(100_000)}
total = sys.getsizeof(items) + sum(map(sys.getsizeof, items))
print(total > 5_000_000)
```

```text
True
```

## Фильтр Блума

Битовый массив и несколько хеш-функций. При добавлении биты ставятся; элемент «возможно есть», если все его биты установлены. Пропусков не бывает.

```python
from hashlib import blake2b

class Bloom:
    def __init__(self, bits, hashes):
        self.m, self.k, self.value = bits, hashes, 0

    def _positions(self, item):
        d = blake2b(item.encode(), digest_size=16).digest()
        h1, h2 = int.from_bytes(d[:8]), int.from_bytes(d[8:]) | 1
        return [(h1 + i * h2) % self.m for i in range(self.k)]

    def add(self, item):
        for p in self._positions(item):
            self.value |= 1 << p

    def __contains__(self, item):
        return all(self.value >> p & 1 for p in self._positions(item))

seen = Bloom(10_000, 7)
for i in range(1000):
    seen.add(f"user-{i}")

print(all(f"user-{i}" in seen for i in range(1000)))
false_positives = sum(f"other-{i}" in seen for i in range(10_000))
print(0.003 < false_positives / 10_000 < 0.015)
```

```text
True
True
```

## Выбор размера

Для `n` элементов и доли ложных срабатываний `p`: `m = −n·ln p / (ln 2)²` бит и `k = (m/n)·ln 2` хешей.

```python
from math import log, ceil

def bloom_size(n, p):
    bits = ceil(-n * log(p) / log(2) ** 2)
    return bits, round(bits / n * log(2))

for p in (0.01, 0.001):
    bits, hashes = bloom_size(1_000_000, p)
    print(p, bits // 8 // 1024, "KiB", hashes, "hashes")
```

```text
0.01 1170 KiB 7 hashes
0.001 1755 KiB 10 hashes
```

## Сценарий: фильтр перед базой данных

Сервис получает запросы к несуществующим пользователям (боты перебирают имена). Каждый такой запрос бьёт по базе. Фильтр Блума, построенный по списку существующих имён, отсекает почти все «призраки» без обращения к базе.

```python
from hashlib import blake2b

class Bloom:
    def __init__(self, bits, hashes):
        self.m, self.k, self.value = bits, hashes, 0

    def _positions(self, item):
        d = blake2b(item.encode(), digest_size=16).digest()
        h1, h2 = int.from_bytes(d[:8]), int.from_bytes(d[8:]) | 1
        return [(h1 + i * h2) % self.m for i in range(self.k)]

    def add(self, item):
        for p in self._positions(item):
            self.value |= 1 << p

    def __contains__(self, item):
        return all(self.value >> p & 1 for p in self._positions(item))

# A slow "database" of registered users, guarded by a Bloom filter
database = {f"user-{i}": i for i in range(10_000)}
db_reads = 0

def lookup(name, guard):
    global db_reads
    if guard is not None and name not in guard:
        return None                       # definitely absent: no database read
    db_reads += 1
    return database.get(name)

guard = Bloom(bits=100_000, hashes=7)    # 10 bits per user
for name in database:
    guard.add(name)

# 20,000 requests: half for real users, half for names that do not exist
requests = [f"user-{i}" for i in range(10_000)] + [f"ghost-{i}" for i in range(10_000)]
found = sum(lookup(name, guard) is not None for name in requests)
print("found:", found, "| database reads with the filter:", db_reads)
print("reads without the filter:", len(requests))
print("filter size:", guard.m // 8, "bytes; the dict of names alone takes more than", 10_000 * 50, "bytes")

# False-positive rate as the filter fills up
for count in (1_000, 10_000, 30_000):
    bf = Bloom(100_000, 7)
    for i in range(count):
        bf.add(f"user-{i}")
    wrong = sum(f"ghost-{i}" in bf for i in range(20_000))
    print(f"{count:>6} elements in 100000 bits: false positives {wrong / 20_000:.3%}")
```

```text
found: 10000 | database reads with the filter: 10079
reads without the filter: 20000
filter size: 12500 bytes; the dict of names alone takes more than 500000 bytes
  1000 elements in 100000 bits: false positives 0.000%
 10000 elements in 100000 bits: false positives 0.830%
 30000 elements in 100000 bits: false positives 40.205%
```

### Разбор

- Все 10 000 настоящих пользователей найдены: ложноотрицательных нет. Ответ «нет» от фильтра всегда верен, а «да» значит «возможно»: чтение базы подтверждает или опровергает.
- Чтений базы вышло чуть больше 10 000: к настоящим пользователям добавились 79 ложноположительных «призраков». Без фильтра были бы все 20 000 обращений.
- Размер фильтра — 12 500 байт на 10 000 имён, то есть 10 бит на элемент; сами имена в словаре занимают на порядок больше.
- Последний блок показывает цену переполнения: при 1000 элементов ошибок практически нет, при проектной ёмкости (10 000) 0,83 %, а при тройной ёмкости (30 000) уже 40 %. Размер фильтра выбирают по ожидаемому числу элементов и допустимой доле ошибок (формулы — в разделе «Sizing»).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| отсечь заведомо отсутствующие ключи перед дорогим чтением | фильтр Блума | чтение без защиты |
| проверка «видели ли уже» в потоке миллиардов элементов | фильтр Блума | `set` (память) |
| нужен точный ответ и удаление | `set`, хеш-таблица ([модуль 03](../03-stacks-queues-hash-tables/basics.ru.md)) | фильтр Блума |
| считать частоты событий приблизительно | Count-Min Sketch ([продвинутая теория](advanced.ru.md)) | словарь счётчиков |
| считать число различных элементов | HyperLogLog | `set` |

Сравнение с аналогами: Фильтр Блума — 10 бит на элемент при ~1 % ошибок против десятков байт в `set`; цена — ложноположительные ответы и невозможность удаления. Те же идеи используют кэши и базы: [Redis](../../../redis/overview.ru.md) предоставляет модуль фильтров Блума, LSM-движки (RocksDB, Cassandra) ставят их перед чтением с диска ([внутреннее устройство БД](../../../databases-internals/overview.ru.md)).

## Попробуйте сами

1. Что произойдёт с долей ложноположительных ответов, если уменьшить число бит вдвое при тех же элементах?
2. Почему «нет» от фильтра надёжно, а «да» нет?
3. Почему для сохраняемого на диск фильтра нельзя использовать встроенный `hash()`?

<details>
<summary>Ответы</summary>

1. Она вырастет: заполнение массива станет больше, и больше случайных элементов найдёт все свои биты установленными.
2. Бит выставляется при добавлении, поэтому добавленный элемент всегда найдёт свои биты (нет ложноотрицательных). Но чужие элементы могли выставить те же биты, что и ваш `k`.
3. `hash()` строки в Python меняется между запусками (рандомизация), и после перезагрузки фильтр ищет не те биты. Нужен стабильный хеш (`blake2b`, `sha256`).

</details>

## Ошибки новичка

- ❌ Считать «возможно есть» точным ответом → ✅ перепроверять в источнике.
- ❌ Добавить больше элементов, чем рассчитано → ✅ следить за заполнением.
- ❌ Брать `hash()` для хранимых структур → ✅ стабильный хеш.

## Итоги

- Фильтр Блума — массив бит и `k` хешей: добавление ставит биты, проверка читает их.
- Ответ «нет» всегда верен; «да» означает «возможно» и требует проверки по источнику.
- Память — около 10 бит на элемент при ~1 % ложноположительных; формулы в разделе «Sizing».
- При превышении проектной ёмкости доля ошибок быстро растёт.
- Хеши должны быть стабильными, если фильтр сохраняется.

**Дальше:** как делить работу и ресурсы в сетях потоков и паросочетаний — в [модуле 16](../16-flows-and-matching/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: hashlib.blake2b](https://docs.python.org/3/library/hashlib.html#hashlib.blake2b)
- [Redis: Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/)
