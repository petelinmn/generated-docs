---
title: "Византийские сбои: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Византийские сбои: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## PBFT

**Practical Byzantine Fault Tolerance** (Castro и Liskov) работает с лидером (primary) и `3f+1` репликами:

| Фаза | Что происходит | Зачем |
|---|---|---|
| pre-prepare | лидер назначает запросу номер и рассылает | порядок |
| prepare | реплики подтверждают друг другу, что видели это | не больше одного значения на номер |
| commit | реплики подтверждают, что собрали prepare-кворум | решение переживёт смену лидера |

```python
def pbft(n, f, proposals):
    """proposals: what the (possibly lying) primary sends to each replica. f replicas vote for everything."""
    q = 2 * f + 1
    honest = list(proposals)
    decided = {}
    prepared = {}
    for r in honest:
        v = proposals[r]
        votes = sum(proposals[o] == v for o in honest) + f      # honest PREPAREs for v + faulty ones
        prepared[r] = v if votes >= q else None
    for r in honest:
        v = prepared[r]
        commits = sum(prepared[o] == v for o in honest) + f
        decided[r] = v if v is not None and commits >= q else None
    return decided

print("honest primary: ", pbft(4, 1, {1: "x", 2: "x", 3: "x"}))
print("lying primary:  ", pbft(4, 1, {1: "x", 2: "x", 3: "y"}))
print("split in half:  ", pbft(4, 1, {1: "x", 2: "y", 3: "z"}))
```

```text
honest primary:  {1: 'x', 2: 'x', 3: 'x'}
lying primary:   {1: 'x', 2: 'x', 3: None}
split in half:   {1: None, 2: None, 3: None}
```

Честный лидер — все решают `x`. Лгущий лидер — те, кто получил большинство, решают `x`, третья реплика не решает ничего (позже догонит). Если лидер разделил всех, никто не решает: безопасность сохранена, а **смена представления** (view change) выберет нового лидера. Модель упрощена: нет смены представления, номеров и задержек.

Уменьшим кворум до `f+1`:

```python
def pbft_small_quorum(proposals, q, f=1):
    out = {}
    for r, v in proposals.items():
        votes = sum(p == v for p in proposals.values()) + f
        out[r] = v if votes >= q else None
    return out

print("quorum f+1:", pbft_small_quorum({1: "x", 2: "x", 3: "y"}, q=2))
```

```text
quorum f+1: {1: 'x', 2: 'x', 3: 'y'}
```

Честные реплики приняли разные значения.

## Что дают подписи и MAC

```python
import hmac, hashlib

KEYS = {"A": b"key-a", "B": b"key-b"}        # real BFT uses public-key signatures or per-pair MACs

def sign(node, msg):
    return hmac.new(KEYS[node], msg.encode(), hashlib.sha256).hexdigest()[:16]

def verify(node, msg, tag):
    return hmac.compare_digest(sign(node, msg), tag)

tag = sign("A", "view=1 seq=7 value=x")
print("original:", verify("A", "view=1 seq=7 value=x", tag))
print("altered: ", verify("A", "view=1 seq=7 value=y", tag))
print("replayed in another view:", verify("A", "view=2 seq=7 value=x", tag))
```

```text
original: True
altered:  False
replayed in another view: False
```

Изменённое или переигранное в другом представлении сообщение не проходит проверку, потому что номер представления входит в подписанные данные. Но предатель по-прежнему может подписать два разных сообщения — это доказуемая ложь, которую замечают, сравнивая сообщения. Подробнее о [MAC](../../../cryptography/modules/02-hashes-and-mac/basics.ru.md) и [подписях](../../../cryptography/modules/06-digital-signatures/basics.ru.md).

## Цена

Фазы prepare и commit — «все всем», `O(n²)` сообщений, поэтому классический PBFT рассчитан на десятки узлов. **HotStuff** делает коммуникацию линейной, собирая голоса у лидера. ⚠️ по статье.

## Блокчейны: обзор

В открытой сети участников никто не регистрирует, и один противник может создать тысячи личностей (**Sybil-атака**). Голос поэтому привязывают к ресурсу: **proof of work** (вычисления) или **proof of stake** (залог).

```python
def block_hash(prev, data, nonce):
    return hashlib.sha256(f"{prev}|{data}|{nonce}".encode()).hexdigest()

def mine(prev, data, zeros=4):
    nonce = 0
    while not block_hash(prev, data, nonce).startswith("0" * zeros):
        nonce += 1
    return nonce, block_hash(prev, data, nonce)

def build(items):
    chain, prev = [], "genesis"
    for d in items:
        nonce, hsh = mine(prev, d)
        chain.append((prev, d, nonce, hsh)); prev = hsh
    return chain

def valid(chain):
    prev = "genesis"
    for p, d, nonce, hsh in chain:
        if p != prev or block_hash(p, d, nonce) != hsh or not hsh.startswith("0000"):
            return False
        prev = hsh
    return True

chain = build(["a->b 5", "b->c 2", "c->a 1"])
print("valid:", valid(chain))
p, d, nonce, hsh = chain[0]
chain[0] = (p, "a->b 500", nonce, hsh)
print("after editing block 0:", valid(chain))
```

```text
valid: True
after editing block 0: False
```

Цепочка хешей делает изменение прошлого заметным: чтобы скрыть правку, надо пересчитать работу этого и всех следующих блоков. Окончательность в proof of work **вероятностная** — блок тем надёжнее, чем глубже; в BFT-протоколах с кворумом она детерминированная. ⚠️ по литературе.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
