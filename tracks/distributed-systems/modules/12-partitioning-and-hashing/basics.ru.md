---
title: "Секционирование и хеширование: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Секционирование и хеширование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы репликации](../05-replication-basics/basics.ru.md), [Основы распределённых систем](../01-fundamentals/basics.ru.md) · **Время:** ~3 ч

Когда данные не помещаются на один узел или он не успевает принимать записи, их делят на **секции** (partitions, shards). Это не репликация: копии повышают доступность, секции — ёмкость; на практике применяют обе. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## О чём этот модуль

Когда заказов больше, чем помещается на одном узле или чем он успевает записывать, данные делят на части (партиции, шарды). Это не репликация: копии дают доступность, части — ёмкость, а на практике используют обе. Главный вопрос — по какому правилу ключ попадает в партицию: от него зависят равномерность нагрузки, стоимость запросов и объём перемещения данных при добавлении узла. Модуль показывает деление по диапазону и по хешу, консистентное хеширование и проблему горячего ключа. Сквозной пример — 4000 заказов магазина и четыре шарда. Опирается на [модуль 05](../05-replication-basics/basics.ru.md) (копии), [модуль 11](../11-crdt/basics.ru.md) (независимые реплики); хеш-функции и словари — из [трека Python](../../../python/modules/03-control-flow-and-functions/basics.ru.md), а структура хешей — в [алгоритмах](../../../algorithms/overview.ru.md).

К концу модуля читатель умеет:

- сравнить деление по диапазону и по хешу по нагрузке и по запросам;
- объяснить, почему `hash(key) % N` плох при изменении числа узлов, и как это решает консистентное хеширование;
- найти горячий ключ и назвать способы его разгрузить;
- понять, какие запросы идут на один шард, а какие на все.

## Почему не hash mod N

Самое простое назначение: `hash(key) % N`. Нагрузка ровная, но посмотрите, что происходит при добавлении узла.

```python
import hashlib, bisect

def h(s):
    return int.from_bytes(hashlib.md5(s.encode()).digest()[:8], "big")   # stable across runs, unlike hash()

keys = [f"user:{i}" for i in range(10_000)]

def mod_owner(key, nodes):
    return nodes[h(key) % len(nodes)]

def moved(owner, before, after):
    return sum(owner(k, before) != owner(k, after) for k in keys) / len(keys)

four, five = ["n1", "n2", "n3", "n4"], ["n1", "n2", "n3", "n4", "n5"]
print(f"hash mod N, 4 -> 5 nodes: {moved(mod_owner, four, five):.1%} of keys move")
```

```text
hash mod N, 4 -> 5 nodes: 80.3% of keys move
```

Переехали четыре ключа из пяти: весь кеш промахивается, а кластер занят копированием. Хеш берётся из MD5, а не из встроенной `hash()`, потому что та для строк различается между запусками.

## Consistent hashing

Узлы и ключи отображаются на **кольцо** хешей; ключ принадлежит первому узлу по часовой стрелке. Новый узел забирает только участки перед своими точками.

```python
def make_ring(nodes, vnodes):
    ring = sorted((h(f"{n}#{i}"), n) for n in nodes for i in range(vnodes))
    return [p for p, _ in ring], [n for _, n in ring]

def ring_owner(key, ring):
    points, owners = ring
    return owners[bisect.bisect(points, h(key)) % len(points)]

r4, r5 = make_ring(four, 100), make_ring(five, 100)
share = sum(ring_owner(k, r4) != ring_owner(k, r5) for k in keys) / len(keys)
print(f"consistent hashing, 4 -> 5 nodes: {share:.1%} of keys move")
print("moved keys that went anywhere but n5:",
      sum(ring_owner(k, r4) != ring_owner(k, r5) and ring_owner(k, r5) != "n5" for k in keys))
```

```text
consistent hashing, 4 -> 5 nodes: 22.0% of keys move
moved keys that went anywhere but n5: 0
```

Переехало около пятой части, причём **только на новый узел** — между старыми ничего не перекладывалось.

## Виртуальные узлы

С одной точкой на узел участки кольца получаются неравными. Каждому узлу дают много точек — **виртуальных узлов** (vnodes).

```python
from collections import Counter

for vnodes in (1, 10, 100, 1000):
    ring = make_ring(five, vnodes)
    load = Counter(ring_owner(k, ring) for k in keys)
    print(f"{vnodes:4} vnodes: min {min(load.values()):5}  max {max(load.values()):5}  max/avg {max(load.values()) / 2000:.2f}")
```

```text
   1 vnodes: min   873  max  3221  max/avg 1.61
  10 vnodes: min  1207  max  3722  max/avg 1.86
 100 vnodes: min  1607  max  2198  max/avg 1.10
1000 vnodes: min  1929  max  2044  max/avg 1.02
```

Тенденция видна, но не монотонна: на этом наборе 10 точек оказались даже хуже одной. Ровная нагрузка появляется при сотнях точек.

## Rendezvous hashing

Альтернатива без кольца: для ключа считают оценку каждого узла и выбирают максимальную.

```python
def hrw_owner(key, nodes):
    return max(nodes, key=lambda n: h(f"{n}|{key}"))      # rendezvous: highest score wins

print(f"rendezvous, 4 -> 5 nodes: {moved(hrw_owner, four, five):.1%} of keys move")
load = Counter(hrw_owner(k, five) for k in keys)
print("max/avg:", round(max(load.values()) / 2000, 2))
```

```text
rendezvous, 4 -> 5 nodes: 20.6% of keys move
max/avg: 1.03
```

Перемещается та же минимальная доля, баланс ровный без vnodes; цена — перебор всех узлов на каждый ключ.

## Что запомнить

- Секция — часть данных; у каждого ключа есть ровно одна секция-владелец.
- `hash mod N` перемещает большинство ключей при изменении N.
- Consistent hashing и rendezvous перемещают только долю нового узла.
- Виртуальные узлы выравнивают нагрузку.
- Диапазоны дают эффективные range-запросы, но создают горячий край.
- Горячий ключ требует отдельного решения: разбить, кешировать, перенаправить чтения.

## Аналогия: картотека на несколько шкафов

Карточки клиентов не помещаются в один шкаф. Можно раскладывать по алфавиту (шкаф «А–Г», «Д–К» ...): удобно искать диапазон, но в «Иванов» окажется половина клиентов, и очередь будет у одного шкафа. Можно раскладывать по случайному «номеру» от фамилии: нагрузка ровная, зато «все клиенты на букву И» лежат везде. А если число шкафов изменится, при простом «номер % число шкафов» придётся перекладывать почти все карточки; ухищрения вроде кольца позволяют переложить лишь долю.

```mermaid
flowchart LR
    K[key] --> F{partition function}
    F -->|range of id| R[shard by interval]
    F -->|hash of key| H[shard by hash]
    F -->|ring| C[consistent hashing]
    R --> Q1[range queries touch few shards]
    H --> Q2[even load, range queries touch all]
```

## Сценарий: 4000 заказов и четыре шарда

Идентификаторы заказов растут со временем; последние 1600 заказов относятся к «часу распродажи», в который покупают всего 20 популярных клиентов. Три функции разбиения: `by_range` (по диапазону идентификаторов), `by_hash_id` (по хешу идентификатора), `by_hash_customer` (по хешу клиента). Хеш — MD5, потому что встроенный `hash()` для строк меняется между запусками. Скрипт `shards.py` использует только стандартную библиотеку (Python 3.13):

```python
import hashlib
from collections import Counter

def h(s):
    return int.from_bytes(hashlib.md5(s.encode()).digest()[:8], "big")

SHARDS = 4
# 4000 orders; order ids grow with time, 60% of orders in the last "sale hour" come from 20 popular customers
orders = []
for i in range(4000):
    customer = f"c{i % 20}" if i >= 2400 else f"c{i % 2000}"
    orders.append({"id": 100_000 + i, "customer": customer, "day": 1 + i // 400})

def by_range(order):                       # contiguous id ranges per shard
    return min((order["id"] - 100_000) // 1000, SHARDS - 1)

def by_hash_id(order):
    return h(str(order["id"])) % SHARDS

def by_hash_customer(order):
    return h(order["customer"]) % SHARDS

print("1. load per shard when ALL traffic is the newest 1000 orders (writes go to the latest ids)")
newest = orders[-1000:]
for name, fn in (("range by id", by_range), ("hash of id", by_hash_id)):
    print(f"  {name:12}", sorted(Counter(fn(o) for o in newest).items()))

print("2. a hot key: the sale hour (orders 2400+) partitioned by customer vs by order id")
sale = orders[2400:]
for name, fn in (("hash of customer", by_hash_customer), ("hash of order id", by_hash_id)):
    load = Counter(fn(o) for o in sale)
    print(f"  {name:17} max/avg {max(load.values()) / (len(sale) / SHARDS):.2f}", sorted(load.values()))

print("3. queries: which shards does each one touch?")
def shards_for(predicate, fn):
    return sorted({fn(o) for o in orders if predicate(o)})
print("  orders of customer c7, sharded by customer  ->", shards_for(lambda o: o["customer"] == "c7", by_hash_customer))
print("  orders of customer c7, sharded by order id  ->", shards_for(lambda o: o["customer"] == "c7", by_hash_id), "(scatter-gather)")
print("  orders of day 3, sharded by id range        ->", shards_for(lambda o: o["day"] == 3, by_range))
print("  orders of day 3, sharded by hash of id      ->", shards_for(lambda o: o["day"] == 3, by_hash_id))
```

```text
1. load per shard when ALL traffic is the newest 1000 orders (writes go to the latest ids)
  range by id  [(3, 1000)]
  hash of id   [(0, 245), (1, 258), (2, 271), (3, 226)]
2. a hot key: the sale hour (orders 2400+) partitioned by customer vs by order id
  hash of customer  max/avg 1.80 [160, 320, 400, 720]
  hash of order id  max/avg 1.03 [389, 390, 410, 411]
3. queries: which shards does each one touch?
  orders of customer c7, sharded by customer  -> [0]
  orders of customer c7, sharded by order id  -> [0, 1, 2, 3] (scatter-gather)
  orders of day 3, sharded by id range        -> [0, 1]
  orders of day 3, sharded by hash of id      -> [0, 1, 2, 3]
```

### Разбор

- Блок 1: запись идёт в последние 1000 заказов. При делении по диапазону идентификаторов все они попали в шард 3 (`[(3, 1000)]`): три остальных простаивают, а один захлёбывается. Монотонно растущий ключ при диапазонном делении — классическая ловушка. Хеш идентификатора распределил тот же поток почти поровну: 245, 258, 271, 226.
- Блок 2: в час распродажи покупают 20 клиентов. Деление по хешу клиента даёт перекос: самый загруженный шард получает 720 заказов при среднем 400 (`max/avg 1.80`), а лёгкий — 160. Горячий ключ нельзя выровнять хешем: все его запросы по определению идут к одному шарду. Хеш идентификатора заказа даёт 1.03, но ломает следующий блок.
- Блок 3: запрос «заказы клиента c7» при делении по клиенту идёт на один шард `[0]`, а при делении по идентификатору заказа — на все четыре (scatter-gather: опросить всех и собрать). Запрос «заказы за день 3» при делении по диапазону затрагивает два шарда, при хешировании — все четыре. Выбор ключа разбиения — это выбор запросов, которые будут дешёвыми.
- Борьба с горячим ключом: добавлять к ключу случайный суффикс (`customer#k`, где `k` пробегает 8 значений) и собирать результат с нескольких шардов; в этом примере такая «соль» снижает перекос с 1.80 до 1.30 ценой того, что чтение клиента идёт на несколько шардов.
- Раздел ниже показывает вторую проблему: при `hash(key) % N` добавление узла перемещает около 80% ключей, а на кольце консистентного хеширования — около 22% и только на новый узел. Виртуальные узлы выравнивают дуги кольца.

## Когда что использовать

| Способ | Подходит | Слабое место |
|---|---|---|
| диапазон по ключу | запросы по диапазону, упорядоченный обход | горячая «хвостовая» партиция при растущих ключах |
| хеш ключа | ровная нагрузка | запросы по диапазону идут на все шарды |
| `hash % N` | простота, постоянное число узлов | массовое перемещение при изменении `N` |
| консистентное хеширование | добавление узлов с малым перемещением | нужны виртуальные узлы для равномерности |
| каталог разбиения | гибкость | отдельный сервис, который нужно реплицировать |

Сравнение: те же вопросы стоят при выборе индекса в базе данных и ключа партиции в Kafka ([партиции и ключи](../../../kafka/overview.ru.md)): ключ определяет и порядок, и равномерность, и стоимость запросов. Готовые решения скрывают механику (Cassandra, DynamoDB, Redis Cluster, MongoDB), но ответственность за выбор ключа остаётся за вами.

## Попробуйте сами

1. Увеличьте число шардов до 8 и повторите блок 2 для хеша клиента. Исчезнет ли перекос?
2. Какие шарды затрагивает запрос «заказы за день 3» при делении по диапазону?
3. Почему нельзя использовать встроенный `hash()` Python для распределения?

<details>
<summary>Ответы</summary>

1. Нет, стало хуже: `max/avg 2.0` и заняты только 7 из 8 шардов. Двадцать клиентов не раскладываются на восемь шардов ровно; больше узлов не лечит горячие ключи.
2. Шарды 0 и 1: идентификаторы дня 3 лежат на границе интервалов 0–999 и 1000–1999.
3. Для строк он зависит от случайной «соли» процесса и даёт разные значения при разных запусках, поэтому один и тот же ключ попадал бы в разные шарды; нужен стабильный хеш (MD5, MurmurHash).

</details>

## Итоги

- Партиции дают ёмкость, копии — доступность; обычно нужны обе.
- Диапазон удобен для диапазонных запросов, но при растущих ключах перегружает последнюю партицию; хеш даёт ровную нагрузку, но разносит диапазоны.
- `hash % N` перемещает почти все ключи при изменении `N`; консистентное хеширование — долю.
- Горячий ключ хешем не лечится: нужна «соль» или кэш.

**Дальше:** в партицированных системах популярны схемы без выделенного лидера, где любой узел принимает запись. Как они устроены и чем платят — в модуле [«Dynamo и безлидерная репликация»](../13-dynamo-and-leaderless/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
