---
title: "Paxos и родственные протоколы"
lang: ru
track: distributed-systems
kind: module
doc: overview
slug: 09-paxos-and-relatives
part: 2
levels: [1, 2, 3, 4]
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos и родственные протоколы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Paxos выбирает значение двумя фазами: prepare (обещание и возврат уже принятого) и accept; ключевое правило безопасности — взять принятое значение с наибольшим номером. Проверено: 0 нарушений на 3000 расписаниях, 3000 из 3000 без правила; живость не гарантируется (дуэль предлагающих). Multi-Paxos, VR, Zab и Raft эквивалентны по безопасности.

## Ключевые идеи

- Две фазы: prepare (обещание) и accept; значение выбрано, когда принято большинством.
- Безопасность: в фазе 2 взять принятое значение с наибольшим номером.
- Без этого правила 3000 из 3000 расписаний выбирают два значения.
- Живость не гарантируется: дуэль предлагающих; лекарство — случайные задержки и единый лидер.
- Нужно большинство принимающих: 2 из 5 — решения нет.
- Multi-Paxos: фаза 1 один раз для лидера, затем только фаза 2.
- VR, Zab, Raft — родственники с тем же уровнем безопасности.

## Минимальный пример

```python
rng = random.Random(0)
acc = [Acceptor() for _ in range(5)]
p1 = Proposer(1, "A", 2)
while not p1.decided: p1.step(acc, rng)
p2 = Proposer(2, "B", 2)
while not p2.decided: p2.step(acc, rng)
print(p1.decided, p2.decided)
```

```text
(1, 'A') (2, 'A')
```

## Когда применять, а когда нет

- ✅ Чтобы понять консенсус глубже Raft и читать статьи по Paxos, VR, Zab.
- ✅ Как образец проверки безопасности случайными расписаниями.
- ❌ Как готовая реализация: у модели нет диска, смены лидера и журнала.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | роли и две фазы Paxos, однозначный Paxos, нужное число принимающих |
| [2. Продвинутая](advanced.ru.md) | проверка безопасности на расписаниях, сломанный Paxos, дуэль предлагающих, Multi-Paxos и родственники |
| [3. Экспертная](expert.ru.md) | инвариант P2c, Flexible Paxos, Fast Paxos и EPaxos, потеря состояния принимающего, код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: консенсус и Raft](../08-consensus-and-raft/overview.ru.md)
- [Следующий модуль: распределённые транзакции](../10-distributed-transactions/overview.ru.md)
- [Основы репликации](../05-replication-basics/overview.ru.md)
- [Spanner и NewSQL](../14-spanner-and-newsql/overview.ru.md)
- [Тестирование распределённых систем](../16-testing-distributed-systems/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
