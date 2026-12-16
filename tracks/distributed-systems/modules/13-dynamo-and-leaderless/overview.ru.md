---
title: "Системы без лидера"
lang: ru
track: distributed-systems
kind: module
doc: overview
slug: 13-dynamo-and-leaderless
part: 3
levels: [1, 2, 3, 4]
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Системы без лидера

🌐 **Русский** · [English](overview.en.md)

## Коротко

В системах без лидера (стиль Dynamo) клиент или координатор пишет сразу в несколько реплик и читает из нескольких. Sloppy quorum принимает запись, даже когда два из трёх «своих» узлов недоступны, но до передачи подсказок чтение с них её не видит. Расхождения лечат read repair и anti-entropy по деревьям Меркла (21 сравнение вместо 1024). Удаление требует надгробия, иначе удалённое воскресает.

## Ключевые идеи

- `W + R > N` даёт пересечение кворумов, но не линеаризуемость.
- Sloppy quorum пишет на запасные узлы ради доступности и ломает пересечение.
- Hinted handoff возвращает записи владельцам.
- Read repair чинит то, что читают; anti-entropy — всё остальное.
- Деревья Меркла находят расхождения, сравнивая малую часть хешей.
- Удаление — это запись надгробия.

## Минимальный пример

```python
nodes["B"].up = nodes["C"].up = False
print(write("k", 1, "v1"), write("k", 2, "v2", sloppy=True))
```

```text
False True
```

## Когда применять, а когда нет

- ✅ Важна доступность записи и предсказуемая задержка; конфликты можно слить.
- ✅ Ключ-значение большого масштаба в нескольких датацентрах.
- ❌ Нужны транзакции, уникальность или чтение строго последней записи.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | sloppy quorum, hinted handoff, read repair |
| [2. Продвинутая](advanced.ru.md) | деревья Меркла, надгробия, конфликты, N/W/R |
| [3. Экспертная](expert.ru.md) | устройство, механизмы, подвохи, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Основы репликации (кворумы)](../05-replication-basics/overview.ru.md)
- [Время и порядок событий](../02-time-and-ordering/overview.ru.md)
- [Обнаружение сбоев](../04-failure-detection/overview.ru.md)
- [CAP и PACELC](../07-cap-and-pacelc/overview.ru.md)
- [CRDT](../11-crdt/overview.ru.md)
- [Секционирование и хеширование](../12-partitioning-and-hashing/overview.ru.md)
- [Следующий модуль: Spanner и NewSQL](../14-spanner-and-newsql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
