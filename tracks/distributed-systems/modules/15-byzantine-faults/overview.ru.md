---
title: "Византийские сбои"
lang: ru
track: distributed-systems
kind: module
doc: overview
slug: 15-byzantine-faults
part: 3
levels: [1, 2, 3, 4]
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Византийские сбои

🌐 **Русский** · [English](overview.en.md)

## Коротко

Византийский узел не просто падает, а лжёт: шлёт разным получателям разное. С тремя узлами и одним предателем честные принимают противоположные решения. Нужно `n ≥ 3f+1` и кворумы `2f+1`, которые пересекаются хотя бы по одному честному узлу. PBFT делает это тремя фазами; блокчейны решают ту же задачу при открытом членстве, заменяя голосование доказательством работы или долей.

## Ключевые идеи

- Византийский узел может говорить разным узлам разное (equivocation).
- Для `f` таких узлов нужно не менее `3f+1`.
- Кворум `2f+1`: два кворума пересекаются минимум по одному честному.
- Подписи не дают подделать чужое сообщение, но не мешают лгать от своего имени.
- PBFT: pre-prepare, prepare, commit; смена лидера при его неисправности.
- Открытое членство требует защиты от Sybil-атаки: работа или доля.

## Минимальный пример

```python
print(majority(["attack", "retreat", "attack"]), majority(["attack", "retreat", "retreat"]))
```

```text
attack retreat
```

## Когда применять, а когда нет

- ✅ Участники не доверяют друг другу: межорганизационные реестры, блокчейны.
- ✅ Системы, где произвольный сбой одного узла катастрофичен и реплики независимы.
- ❌ Обычные сервисы в своём датацентре: crash-fault консенсус дешевле.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | equivocation, почему 3f+1 |
| [2. Продвинутая](advanced.ru.md) | PBFT, подписи, цена, блокчейны |
| [3. Экспертная](expert.ru.md) | устройство, сравнение с Raft, подвохи, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Основы распределённых систем (модели сбоев)](../01-fundamentals/overview.ru.md)
- [Консенсус и Raft](../08-consensus-and-raft/overview.ru.md)
- [Paxos и родственные](../09-paxos-and-relatives/overview.ru.md)
- [Следующий модуль: тестирование](../16-testing-distributed-systems/overview.ru.md)
- [Криптография: хеши и MAC](../../../cryptography/modules/02-hashes-and-mac/overview.ru.md)
- [Криптография: цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
