---
title: "Системы без лидера: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Системы без лидера: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы репликации](../05-replication-basics/basics.ru.md), [Секционирование и хеширование](../12-partitioning-and-hashing/basics.ru.md) · **Время:** ~3 ч

**Репликация без лидера** (leaderless replication) не выбирает главную реплику: запись идёт на `N` узлов и считается успешной после `W` подтверждений, чтение опрашивает `R`. Нет переключения лидера — нет простоя при его отказе, но конфликты и расхождения приходится лечить самим. Название «стиль Dynamo» — по статье Amazon; сервис DynamoDB устроен иначе. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## О чём этот модуль

Для корзины магазина простой на время выбора нового лидера недопустим: покупатель должен иметь возможность добавить товар всегда. Безлидерная репликация (стиль Dynamo) не выбирает ведущего: запись идёт на несколько узлов и считается успешной после `W` подтверждений, чтение опрашивает `R` узлов. Раздел ниже показывает неточный кворум и передачу с подсказками, когда узел недоступен. Этот модуль добавляет вторую половину картины: как хранятся одновременные версии (siblings), как их обнаруживают векторные часы, как приложение их сливает и как копии находят расхождения фоновым обменом. Сквозной пример — корзина `cart:7`. Опирается на [модуль 05](../05-replication-basics/basics.ru.md) (кворумы), [модуль 02](../02-time-and-ordering/basics.ru.md) (векторные часы), [модуль 11](../11-crdt/basics.ru.md) (слияние без координации) и [модуль 12](../12-partitioning-and-hashing/basics.ru.md) (какие узлы отвечают за ключ).

К концу модуля читатель умеет:

- объяснить, как безлидерная система остаётся доступной при отказах;
- описать хранение одновременных версий и роль векторных часов;
- слить версии в приложении и записать результат с доминирующими часами;
- объяснить, как фоновая сверка (anti-entropy) находит расхождение копий.

## Sloppy quorum и подсказки

У ключа есть список «своих» узлов (preference list), здесь `A`, `B`, `C`. **Строгий кворум** принимает запись только на них. **Sloppy quorum** вместо недоступного узла пишет на запасной и оставляет ему **подсказку** (hint): для кого эта запись.

```python
import hashlib

class Node:
    def __init__(self, name):
        self.name, self.up, self.data, self.hints = name, True, {}, []
    def store(self, key, ver, value):
        if ver > self.data.get(key, (0, None))[0]:
            self.data[key] = (ver, value)

nodes = {n: Node(n) for n in "ABCDE"}
HOME = ["A", "B", "C"]                      # preference list of the key, N = 3

def write(key, ver, value, w=2, sloppy=False):
    acks, spare = 0, [n for n in "DE" if nodes[n].up]
    for name in HOME:
        if nodes[name].up:
            nodes[name].store(key, ver, value); acks += 1
        elif sloppy and spare:
            s = nodes[spare.pop(0)]
            s.hints.append((name, key, ver, value)); acks += 1     # keeps the write for the absent owner
    return acks >= w

def read(key, names, r=2):
    seen = [nodes[n].data.get(key, (0, None)) for n in names if nodes[n].up][:r]
    return max(seen, key=lambda x: x[0]) if len(seen) == r else "unavailable"

nodes["B"].up = nodes["C"].up = False
print("strict quorum write:", write("k", 1, "v1"))
print("sloppy quorum write:", write("k", 2, "v2", sloppy=True))
print("hints:", {n: [h[0] for h in nodes[n].hints] for n in "DE"})
nodes["B"].up = nodes["C"].up = True
nodes["A"].up = False
print("read from the home nodes before handoff:", read("k", ["B", "C"]))
```

```text
strict quorum write: False
sloppy quorum write: True
hints: {'D': ['B'], 'E': ['C']}
read from the home nodes before handoff: (0, None)
```

Запись принята, но чтение с домашних узлов не видит ничего: подтверждения `W=2` получены от узлов, не входящих в список. Условие `W + R > N` здесь ничего не гарантирует.

## Hinted handoff

Когда владельцы вернулись, запасные узлы отдают им записи.

```python
def handoff():
    moved = 0
    for n in nodes.values():
        keep = []
        for owner, key, ver, value in n.hints:
            if nodes[owner].up:
                nodes[owner].store(key, ver, value); moved += 1
            else:
                keep.append((owner, key, ver, value))
        n.hints = keep
    return moved

print("hints delivered:", handoff())
print("read from the home nodes after handoff:", read("k", ["B", "C"]))
nodes["A"].up = True
```

```text
hints delivered: 2
read from the home nodes after handoff: (2, 'v2')
```

Подсказки — оптимизация, а не гарантия: если запасной узел потеряет диск до передачи, запись может остаться в меньшинстве копий или пропасть.

## Read repair

Читая из нескольких реплик, координатор замечает отставших и дописывает им новую версию.

```python
def read_repair(key, names):
    replies = {n: nodes[n].data.get(key, (0, None)) for n in names}
    newest = max(replies.values(), key=lambda x: x[0])
    stale = [n for n, v in replies.items() if v[0] < newest[0]]
    for n in stale:
        nodes[n].store(key, *newest)
    return newest, stale

nodes["C"].up = False
write("k", 3, "v3")
nodes["C"].up = True
print(read_repair("k", ["B", "C"]))
print(read_repair("k", ["B", "C"]))
```

```text
((3, 'v3'), ['C'])
((3, 'v3'), [])
```

Первое чтение нашло отставшую реплику `C` и починило её, второе расхождений уже не увидело.

## Что запомнить

- `W + R > N` даёт пересечение кворумов, но не линеаризуемость.
- Sloppy quorum пишет на запасные узлы ради доступности и ломает пересечение.
- Hinted handoff возвращает записи владельцам.
- Read repair чинит то, что читают; anti-entropy — всё остальное.
- Деревья Меркла находят расхождения, сравнивая малую часть хешей.
- Удаление — это запись надгробия.

## Аналогия: несколько секретарей без главного

В компании три секретаря ведут одну папку клиента, и главного нет: клиент может прийти к любому. Если двое записали разные правки одновременно, при сверке в папке окажутся обе версии, и тот, кто их видит, решает, как объединить, и подписывает результат так, чтобы он «перекрывал» обе. А чтобы не сверять всю картотеку, секретари сравнивают контрольные суммы ящиков и разбирают только те, где суммы разошлись.

```mermaid
flowchart LR
    C1[client 1] -->|write| R0[replica 0]
    C2[client 2] -->|write| R1[replica 1]
    R0 <-->|anti-entropy: compare bucket hashes| R1
    R0 --> S[siblings: book | pen]
    S -->|application merges| M["[book, pen] with dominating clock"]
```

## Сценарий: одновременные правки корзины и фоновая сверка

`Replica` хранит для ключа список версий «часы — значение»: новая версия вытесняет те, которые она «перекрывает», старую запись игнорирует, а при одновременных оставляет обе (siblings). `digest` — упрощённая замена дерева Меркла: один хеш на корзину ключей. `anti_entropy` сравнивает хеши двух реплик и обменивается только теми ключами, чьи корзины разошлись. Скрипт `dynamo.py` использует только стандартную библиотеку (Python 3.13):

```python
import hashlib

def compare(x, y):
    le, ge = all(a <= b for a, b in zip(x, y)), all(a >= b for a, b in zip(x, y))
    return "equal" if le and ge else "before" if le else "after" if ge else "concurrent"

class Replica:
    """Stores siblings per key: a list of (vector clock, value). Newer versions replace the ones they dominate."""
    def __init__(self, idx):
        self.idx, self.data = idx, {}
    def put(self, key, clock, value):
        kept = []
        for c, v in self.data.get(key, []):
            rel = compare(c, clock)
            if rel in ("before", "equal"):
                continue                               # dominated by the new version
            if rel == "after":
                return                                 # the stored version is newer: ignore the write
            kept.append((c, v))                        # concurrent: keep both as siblings
        kept.append((clock, value))
        self.data[key] = kept
    def get(self, key):
        return self.data.get(key, [])

def digest(replica, buckets=4):
    """A flat stand-in for a Merkle tree: one hash per bucket of keys."""
    out = []
    for b in range(buckets):
        items = sorted((k, str(v)) for k, v in replica.data.items() if int(hashlib.md5(k.encode()).hexdigest(), 16) % buckets == b)
        out.append(hashlib.md5(str(items).encode()).hexdigest()[:6])
    return out

def anti_entropy(a, b, buckets=4):
    da, db = digest(a, buckets), digest(b, buckets)
    differ = [i for i in range(buckets) if da[i] != db[i]]
    for k in set(a.data) | set(b.data):
        if int(hashlib.md5(k.encode()).hexdigest(), 16) % buckets in differ:
            for c, v in list(a.get(k)):
                b.put(k, c, v)
            for c, v in list(b.get(k)):
                a.put(k, c, v)
    return differ

r0, r1, r2 = Replica(0), Replica(1), Replica(2)
print("1. two clients write the same cart concurrently through different replicas")
r0.put("cart:7", (1, 0, 0), ["book"])
r1.put("cart:7", (0, 1, 0), ["pen"])
print("  r0 holds:", r0.get("cart:7"))
print("  r1 holds:", r1.get("cart:7"))

print("2. anti-entropy exchange")
differ = anti_entropy(r0, r1)
print("  buckets that differed:", differ)
print("  r0 holds:", r0.get("cart:7"))
print("  r1 holds:", r1.get("cart:7"))

print("3. the application merges the siblings and writes the result with a dominating clock")
sibs = r0.get("cart:7")
merged_clock = tuple(max(c[i] for c, _ in sibs) for i in range(3))
merged_clock = (merged_clock[0] + 1, merged_clock[1], merged_clock[2])
merged_value = sorted({x for _, v in sibs for x in v})
r0.put("cart:7", merged_clock, merged_value)
print("  r0 holds:", r0.get("cart:7"))
anti_entropy(r0, r1)
print("  r1 after exchange:", r1.get("cart:7"))
print("  digests equal:", digest(r0) == digest(r1))
```

```text
1. two clients write the same cart concurrently through different replicas
  r0 holds: [((1, 0, 0), ['book'])]
  r1 holds: [((0, 1, 0), ['pen'])]
2. anti-entropy exchange
  buckets that differed: [3]
  r0 holds: [((0, 1, 0), ['pen']), ((1, 0, 0), ['book'])]
  r1 holds: [((0, 1, 0), ['pen']), ((1, 0, 0), ['book'])]
3. the application merges the siblings and writes the result with a dominating clock
  r0 holds: [((2, 1, 0), ['book', 'pen'])]
  r1 after exchange: [((2, 1, 0), ['book', 'pen'])]
  digests equal: True
```

### Разбор

- Блок 1: два клиента записали корзину через разные реплики, не видя друг друга. Каждая реплика знает только свою версию: `(1,0,0)` с книгой и `(0,1,0)` с ручкой. Без лидера никто не выбрал победителя, и система осталась доступной на запись.
- Блок 2: сверка нашла, что различается одна корзина хешей (`[3]`), и обменяла ключи только из неё. После обмена обе реплики держат две несравнимые версии. Чтение вернёт обе, и клиент увидит, что есть конфликт. Сверять всё содержимое было бы дорого; дерево хешей экономит передачу, когда расхождений мало.
- Блок 3: приложение сливает версии (объединение товаров `[book, pen]`) и пишет результат с часами `(2,1,0)`, которые больше обоих и потому вытесняют их. После обмена на второй реплике тоже одна версия, хеши равны. Слияние — ответственность приложения (или CRDT, [модуль 11](../11-crdt/basics.ru.md)): хранилище лишь сохраняет конфликт, а не решает его.
- Последняя цена безлидерности: слабые гарантии. Неточный кворум (раздел ниже) не гарантирует, что чтение увидит последнюю запись, даже при `W + R > N`, а удалённое значение может вернуться, если «надгробие» очистили раньше, чем сверка дошла до отставшей копии.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| безлидерная (Dynamo, Cassandra, Riak) | всегда доступная запись, много регионов | сильная согласованность, транзакции |
| с ведущим | простая модель, транзакции | долгий простой при отказе ведущего |
| слияние в приложении | свои правила, siblings | сложно: легко ошибиться |
| CRDT | автоматическое слияние | операции с инвариантами |
| «последняя запись побеждает» | допустима потеря | корзины, документы |

Сравнение: модель близка к распределённой системе контроля версий: ветки расходятся без блокировок, а слияние делает человек или правило. Исторический пример — корзина Amazon из статьи про Dynamo; современные потомки: Cassandra (с выбором уровня согласованности), DynamoDB, Riak.

## Попробуйте сами

1. Запишите на одну реплику версии `(1,0,0)`, затем `(2,0,0)`. Сколько версий останется?
2. Затем запишите устаревшую версию `(0,0,0)`. Что произойдёт?
3. Совпадают ли `digest` пустой реплики и реплики с одним ключом?

<details>
<summary>Ответы</summary>

1. Одна: `(2,0,0)` перекрывает `(1,0,0)`, и старая версия вытеснена.
2. Ничего: запись игнорируется, потому что хранимая версия новее. Старые обновления, пришедшие с опозданием, не откатывают данные.
3. Нет (`False`): хеш корзины с ключом отличается, и сверка передаст этот ключ.

</details>

## Итоги

- Без лидера запись всегда принимается, но одновременные версии сосуществуют (siblings).
- Векторные часы отличают «новее» от «одновременно»; слияние делает приложение или CRDT.
- Фоновая сверка по деревьям хешей находит расхождения без полного сравнения.
- Цена — слабые гарантии: чтение не обязано видеть последнюю запись.

**Дальше:** если слабые гарантии не годятся, а нужны и масштаб, и транзакции, обращаются к системам вроде Spanner, которые совмещают консенсус и точные часы. Это тема модуля [«Spanner и NewSQL»](../14-spanner-and-newsql/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
