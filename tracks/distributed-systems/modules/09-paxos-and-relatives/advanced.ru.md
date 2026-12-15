---
title: "Paxos и родственные протоколы: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos и родственные протоколы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Проверка безопасности

Безопасность Paxos — «никогда не выбираются два разных значения» — проверим на 3000 случайных расписаний: три предлагающих с разными значениями (`A`, `B`, `C`), пять принимающих, потери сообщений (доступны 50%, 80% или 100% принимающих на каждый обмен), 60 шагов.

```python
# (Acceptor, Proposer, chosen_values from above)
violations = decided_runs = 0
for seed in range(3000):
    rng = random.Random(seed)
    acc = [Acceptor() for _ in range(5)]
    props = [Proposer(i + 1, "ABC"[i], 3) for i in range(3)]
    seen = set()
    for _ in range(60):
        p = rng.choice(props)
        if p.decided: continue
        p.step(acc, rng, reach=rng.choice([0.5, 0.8, 1.0]))          # random message loss
        seen |= chosen_values(acc)
    violations += len(seen) > 1
    decided_runs += any(p.decided for p in props)
print("schedules:", 3000, "| runs where some proposer decided:", decided_runs, "| runs where two different values were chosen:", violations)
```

```text
schedules: 3000 | runs where some proposer decided: 3000 | runs where two different values were chosen: 0
```

Ни в одном из 3000 расписаний не выбрано два разных значения, а в каждом какой-то предлагающий принял решение. Это не доказательство, а **проверка на случайных расписаниях**: она ловит ошибку, если ошибка частая. Покажем, что проверка чувствительна — **сломаем** алгоритм, убрав правило «взять уже принятое значение»:

```python
# (Acceptor, Proposer, chosen_values from above)
class BrokenProposer(Proposer):
    def step(self, acceptors, rng, reach=1.0):
        quorum = len(acceptors) // 2 + 1
        ok = [a for a in acceptors if rng.random() < reach]
        if self.phase == 1:
            promises = [r for r in (a.prepare(self.n) for a in ok) if r]
            if len(promises) >= quorum: self.v, self.phase = self.value, 2          # BUG: ignores already accepted values
            else: self.next_round()
        else:
            acks = sum(a.accept(self.n, self.v) for a in ok)
            if acks >= quorum: self.decided = (self.n, self.v)
            else: self.next_round()

violations = 0
for seed in range(3000):
    rng = random.Random(seed)
    acc = [Acceptor() for _ in range(5)]
    props = [BrokenProposer(i + 1, "ABC"[i], 3) for i in range(3)]
    seen = set()
    for _ in range(60):
        p = rng.choice(props)
        if p.decided: continue
        p.step(acc, rng, reach=rng.choice([0.5, 0.8, 1.0]))
        seen |= chosen_values(acc)
    violations += len(seen) > 1
print("broken Paxos: runs where two different values were chosen:", violations, "of 3000")
```

```text
broken Paxos: runs where two different values were chosen: 3000 of 3000
```

В **всех 3000** расписаниях сломанный алгоритм выбрал два разных значения: безопасность нарушена. Значит, правило в фазе 2 — не оптимизация, а необходимое условие.

## Живость: дуэль предлагающих

Paxos безопасен всегда, но **не гарантирует завершения** (FLP, [модуль 08](../08-consensus-and-raft/advanced.ru.md)). Два предлагающих могут бесконечно мешать друг другу: каждый новый `prepare` обесценивает `accept` другого.

```python
# (Acceptor, Proposer from above)
def duel(schedule, rounds=40, seed=1):
    rng = random.Random(seed)
    acc = [Acceptor() for _ in range(5)]
    p = [Proposer(1, "A", 2), Proposer(2, "B", 2)]
    for step in range(rounds):
        who = p[step % 2] if schedule == "alternating" else rng.choice(p)
        if not who.decided: who.step(acc, rng)
        if p[0].decided or p[1].decided: return step + 1
    return None

print("livelock schedule: decided after", duel("livelock"), "steps (None = not within 40 steps)")
res = [duel("random", seed=s) for s in range(500)]
print("random schedule: decided within 40 steps in", sum(r is not None for r in res), "of 500 runs; average steps =", round(sum(r for r in res if r) / sum(r is not None for r in res), 1))
```

```text
livelock schedule: decided after None steps (None = not within 40 steps)
random schedule: decided within 40 steps in 500 of 500 runs; average steps = 3.0
```

На «злом» расписании (prepare P1, prepare P2, затем попеременно accept и новый prepare) решение не принято за 40 шагов; на случайном расписании решение приходит в 500 из 500 запусков в среднем за 3 шага. На практике дуэль разрывают **случайные задержки** перед повтором и **выбор единого лидера-предлагающего**.

## От однозначного Paxos к журналу: Multi-Paxos

Однозначный Paxos выбирает одно значение. Реплицированный журнал — последовательность значений: **Multi-Paxos** запускает отдельный экземпляр для каждого индекса журнала. Чтобы не платить две фазы на каждую запись, стабильный **лидер** выполняет фазу 1 **один раз** для всех будущих индексов, а затем шлёт только фазу 2 (⚠️ по литературе). Тогда нормальная работа похожа на Raft: лидер, одна пересылка и подтверждение большинства.

## Родственные протоколы

| Протокол | Идея | Отличие |
|---|---|---|
| Multi-Paxos | отдельный Paxos на индекс журнала, стабильный лидер | допускает «дыры» в журнале; детали не фиксированы |
| Viewstamped Replication (VR) | первичная копия, **представления** (views), смена представления | близок к Raft; появился раньше Paxos Лэмпорта в практичной форме |
| Zab (ZooKeeper) | порядок широковещания «основной → ведомые», эпохи | упор на упорядоченную доставку и восстановление |
| Raft | сильный лидер, журнал без дыр, термины | понятнее; жёсткая структура |

Все они **эквивалентны по безопасности** и отличаются структурой, ограничениями журнала и способом смены лидера. ⚠️ таблица по литературе, не запускалась.

## Чек-лист

- Не реализуйте Paxos «по памяти»: используйте проверенную реализацию (etcd/Raft, ZooKeeper) или сверяйтесь с формальной спецификацией (TLA+).
- Проверка на случайных расписаниях и инъекции сбоев — обязательны ([модуль 16](../16-testing-distributed-systems/overview.ru.md)).
- Уникальные номера предложений (идентификатор + счётчик).
- Состояние принимающего (`promised`, `accepted`) сохранять на диск до ответа.
- Ограничивайте дуэли: случайная задержка и единственный предлагающий.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
