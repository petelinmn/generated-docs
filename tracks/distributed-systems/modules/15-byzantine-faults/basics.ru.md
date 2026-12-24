---
title: "Византийские сбои: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Византийские сбои: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md), [Основы распределённых систем](../01-fundamentals/basics.ru.md) · **Время:** ~3 ч

Raft и Paxos предполагают, что узел либо следует протоколу, либо молчит. **Византийский сбой** (Byzantine fault) — это произвольное поведение: баг, повреждение памяти, взлом. **BFT** (Byzantine fault tolerance) — протоколы, остающиеся корректными, пока таких узлов не больше `f`. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## О чём этот модуль

До сих пор узлы либо выполняли протокол, либо молчали. Византийный отказ — произвольное поведение: ошибка в коде, порча памяти, взлом. Такой узел может сказать разным узлам разное и выдать правдоподобное неверное значение. Протоколы BFT (Byzantine fault tolerance) остаются верными, пока таких узлов не больше `f`. Модуль показывает, почему простого большинства для этого недостаточно, откуда берётся требование `3f + 1` узлов и правило «принять значение, которое сообщили `f + 1` узлов». Сквозной пример — клиент спрашивает баланс счёта у реплик, одна из которых лжёт. Опирается на [модуль 08](../08-consensus-and-raft/basics.ru.md) (Raft предполагает честные узлы и большинство) и [модуль 01](../01-fundamentals/basics.ru.md) (модели отказов); криптографические подписи — в [треке cryptography](../../../cryptography/overview.ru.md).

К концу модуля читатель умеет:

- назвать разницу между отказом остановкой и византийным отказом;
- показать, почему при `n = 3`, `f = 1` честные узлы могут разойтись во мнении;
- вывести `n ≥ 3f + 1` и размер кворума `2f + 1` через пересечение кворумов;
- объяснить правило `f + 1` совпадающих ответов для клиента и цену BFT.

## Почему большинства мало

Три узла, узел `C` — предатель. Честные `A` и `B` хотят принять общее решение большинством.

```python
from collections import Counter

def majority(votes):
    value, n = Counter(votes).most_common(1)[0]
    return value if n > len(votes) // 2 else None

# 3 nodes, node C is a traitor: it tells A "attack" and tells B "retreat"
a_view = ["attack", "retreat", "attack"]     # own vote of A, vote of B, what C told A
b_view = ["attack", "retreat", "retreat"]    # vote of A, own vote of B, what C told B
print("A decides:", majority(a_view))
print("B decides:", majority(b_view))
```

```text
A decides: attack
B decides: retreat
```

`C` сказал каждому то, что склоняет его в свою сторону, и честные разошлись. Простое большинство из `2f+1` узлов, достаточное при падениях, здесь не работает.

## Почему 3f+1

Узел не может ждать ответа всех: `f` из них могут молчать. Значит, он действует по `n - f` ответам. Два таких набора должны пересекаться так, чтобы в пересечении был **честный** узел, который не подтвердит оба противоречивых решения.

```python
from itertools import combinations

def min_honest_overlap(n, f, q):
    """Worst case over all pairs of quorums of size q: honest nodes in the intersection."""
    return min(len(set(x) & set(y)) for x in combinations(range(n), q) for y in combinations(range(n), q)) - f

for n, f, q in ((3, 1, 2), (4, 1, 3), (6, 1, 4), (7, 2, 5)):
    print(f"n={n} f={f} q={q}: honest overlap >= {max(min_honest_overlap(n, f, q), 0)}, "
          f"progress with {f} silent: {n - f >= q}")
```

```text
n=3 f=1 q=2: honest overlap >= 0, progress with 1 silent: True
n=4 f=1 q=3: honest overlap >= 1, progress with 1 silent: True
n=6 f=1 q=4: honest overlap >= 1, progress with 1 silent: True
n=7 f=2 q=5: honest overlap >= 1, progress with 2 silent: True
```

При `n=3` честного пересечения нет. При `n=4` и кворуме 3 оно есть, и прогресс возможен при одном молчащем узле.

## Что запомнить

- Византийский узел может говорить разным узлам разное (equivocation).
- Для `f` таких узлов нужно не менее `3f+1`.
- Кворум `2f+1`: два кворума пересекаются минимум по одному честному.
- Подписи не дают подделать чужое сообщение, но не мешают лгать от своего имени.
- PBFT: pre-prepare, prepare, commit; смена лидера при его неисправности.
- Открытое членство требует защиты от Sybil-атаки: работа или доля.

## Аналогия: свидетели, среди которых есть лжецы

Следователь опрашивает свидетелей, и среди них могут быть подкупленные. Если свидетелей трое и один лжёт, а один молчит, то ответов два, и они расходятся: сказать, кто прав, нельзя. При четырёх свидетелях следователь ждёт трёх ответов: даже если один лжёт, как минимум двое честных скажут одно и то же, и версия, подтверждённая двумя независимыми свидетелями, надёжна. А чтобы два следователя с разными подборками свидетелей не пришли к противоположным выводам, подборки должны пересекаться хотя бы на одном честном свидетеле.

```mermaid
flowchart TD
    C[client] -->|balance?| R1[replica 0: 100]
    C --> R2[replica 1: 100]
    C --> R3[replica 2: 100]
    C --> R4[replica 3: liar: 9999]
    R1 --> A{at least f+1 = 2 equal?}
    R2 --> A
    R3 --> A
    R4 --> A
    A -->|yes| V[accept 100]
```

## Сценарий: баланс счёта у четырёх реплик

Функция `replies` формирует ответы реплик: «лжец» отдаёт правдоподобное неверное значение `9999`, молчащие реплики не отвечают. `accept` принимает значение, только если его назвали минимум `need` разных реплик. Четыре блока: простое большинство из трёх узлов; четыре узла с правилом `f + 1`; проверка пересечения кворумов; стоимость в сообщениях. Скрипт `bft.py` использует только стандартную библиотеку (Python 3.13):

```python
from collections import Counter
from itertools import combinations

TRUE_BALANCE = 100

def replies(n, liars, silent):
    """Answers a client receives to 'what is the balance?'. A liar sends a plausible wrong value."""
    out = {}
    for i in range(n):
        if i in silent:
            continue
        out[i] = 9999 if i in liars else TRUE_BALANCE
    return out

def accept(answers, need):
    """The client accepts a value only if at least `need` different replicas report it."""
    value, count = Counter(answers.values()).most_common(1)[0] if answers else (None, 0)
    return value if count >= need else None

print("1. crash-fault thinking: majority of 3, one liar (f=1)")
for silent in (set(), {0}, {1}):
    a = replies(3, liars={2}, silent=silent)
    print(f"  silent={sorted(silent)} answers={a} -> accepted: {accept(a, need=2)}")

print("2. Byzantine thinking: n=4 (3f+1), accept after f+1 = 2 equal answers, wait for n-f = 3 replies")
for silent in (set(), {0}, {1}):
    a = replies(4, liars={3}, silent=silent)
    got = dict(list(a.items())[:3])               # the client stops after n - f replies
    print(f"  silent={sorted(silent)} first 3 answers={got} -> accepted: {accept(got, need=2)}")

print("3. quorum intersections: do two quorums always share an honest node?")
def honest_overlap(n, f, q):
    return min(len(set(a) & set(b)) for a in combinations(range(n), q) for b in combinations(range(n), q)) - f
for n, f, q in ((3, 1, 2), (4, 1, 3), (7, 2, 5), (6, 2, 4)):
    print(f"  n={n} f={f} quorum={q}: honest in the overlap >= {honest_overlap(n, f, q)}")

print("4. cost: messages of one all-to-all round")
for n in (4, 7, 10, 31):
    print(f"  n={n:2}: {n * (n - 1)} messages, tolerates f={(n - 1) // 3} traitors")
```

```text
1. crash-fault thinking: majority of 3, one liar (f=1)
  silent=[] answers={0: 100, 1: 100, 2: 9999} -> accepted: 100
  silent=[0] answers={1: 100, 2: 9999} -> accepted: None
  silent=[1] answers={0: 100, 2: 9999} -> accepted: None
2. Byzantine thinking: n=4 (3f+1), accept after f+1 = 2 equal answers, wait for n-f = 3 replies
  silent=[] first 3 answers={0: 100, 1: 100, 2: 100} -> accepted: 100
  silent=[0] first 3 answers={1: 100, 2: 100, 3: 9999} -> accepted: 100
  silent=[1] first 3 answers={0: 100, 2: 100, 3: 9999} -> accepted: 100
3. quorum intersections: do two quorums always share an honest node?
  n=3 f=1 quorum=2: honest in the overlap >= 0
  n=4 f=1 quorum=3: honest in the overlap >= 1
  n=7 f=2 quorum=5: honest in the overlap >= 1
  n=6 f=2 quorum=4: honest in the overlap >= 0
4. cost: messages of one all-to-all round
  n= 4: 12 messages, tolerates f=1 traitors
  n= 7: 42 messages, tolerates f=2 traitors
  n=10: 90 messages, tolerates f=3 traitors
  n=31: 930 messages, tolerates f=10 traitors
```

### Разбор

- Блок 1: при трёх репликах и одном лжеце клиент принимает значение, если два ответа совпали. Пока отвечают все трое, это `100`. Если одна честная реплика молчит (`silent=[0]`), остаются два ответа, и они расходятся: `accepted: None`. Клиент не может отличить честную правду от лжи, и система не продвигается. Либо ждать всех (останавливаться при каждом отказе), либо принимать без достаточной защиты.
- Блок 2: при четырёх репликах клиент ждёт `n − f = 3` ответов и принимает значение с `f + 1 = 2` совпадениями. В любом из трёх случаев принято `100`: даже если лжец попал в число трёх, двое честных совпали. Лжец может помешать ответу только большинством лжецов, а оно выходит за допущение «не более `f`».
- Блок 3: пересечение двух кворумов должно содержать честный узел. При `n = 3` и кворуме 2 пересечение может состоять из одного лжеца (`>= 0` честных); при `n = 4` и кворуме 3 хотя бы один честный всегда есть; при `n = 7`, `f = 2` кворум 5 даёт одного честного. Кворум `2f + 1` и общее число `3f + 1` вытекают из условия: кворум должен собираться и когда `f` узлов молчат (`n − f` узлов), и пересечение должно содержать честного (`2q − n > f`).
- Блок 4: цена BFT — число сообщений растёт квадратично: раунд «каждый каждому» при 4 узлах — 12 сообщений, при 31 — 930. Поэтому BFT применяют там, где узлам нельзя доверять (блокчейны, межорганизационные реестры), а внутри одной компании чаще берут Raft.

## Когда что использовать

| Модель отказов | Узлов на `f` отказов | Когда |
|---|---|---|
| остановка (crash): Raft, Paxos | `2f + 1` | свои серверы под вашим контролем |
| византийная: PBFT, HotStuff | `3f + 1` | узлы разных организаций, возможен взлом |
| открытое участие (блокчейн) | защита от Sybil: работа, доля | неизвестные участники |
| одна доверенная сторона | 1 | можно доверять оператору |
| подписи сообщений | не уменьшает `3f + 1`, но не даёт подделывать чужие | почти везде в BFT |

Сравнение: отказ остановкой — как отключение электричества у одного из коллег, византийный — как сотрудник, который сознательно подделывает отчёт. На практике внутри дата-центра византийных отказов боятся редко, а вот в системах без общего владельца (платёжные сети, блокчейны) без BFT нельзя. О защите приложений и подписях — в [application-security](../../../application-security/overview.ru.md) и [cryptography](../../../cryptography/overview.ru.md).

## Попробуйте сами

1. Сделайте лжецами двух реплик из четырёх (`liars={2,3}`) при молчащей `0`. Что примет клиент?
2. Для `n = 7`, `f = 2` примите значение после `n − f = 5` ответов с порогом `f + 1 = 3`. Всё ли в порядке при двух лжецах и двух молчащих?
3. Что будет при пороге `need=1`?

<details>
<summary>Ответы</summary>

1. `9999`: допущение `f = 1` нарушено, двое лжецов совпали, и клиент принял ложь. BFT работает только при выполнении предела `f`.
2. Да: `accepted: 100` (три честных ответа из пяти). Лжецов два, и порог 3 им не набрать.
3. Принимается первый попавшийся ответ, в том числе ложь лжеца: `accept({3: 9999}, 1)` вернёт `9999`. Порог меньше `f + 1` не защищает.

</details>

## Итоги

- Византийный узел может лгать и говорить разным узлам разное; простое большинство из `2f + 1` не защищает.
- Нужно `n ≥ 3f + 1` узлов и кворум `2f + 1`: два кворума пересекаются по честному узлу.
- Клиент принимает значение, названное `f + 1` узлами; меньший порог не защищает.
- Цена — квадратичное число сообщений; BFT нужен там, где узлам нельзя доверять.

**Дальше:** как проверять, что такие системы действительно работают при сбоях, а не только в теории, — последний модуль трека: [«Тестирование распределённых систем»](../16-testing-distributed-systems/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
