---
title: "Декомпозиция"
lang: ru
track: microservices
kind: module
doc: overview
slug: 02-decomposition
part: 1
levels: [1, 2, 3, 4]
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Декомпозиция

🌐 **Русский** · [English](overview.en.md)

## Коротко

Декомпозиция — это выбор границ между сервисами. Хорошая граница проходит по бизнес-возможности или ограниченному контексту: большинство операций остаётся внутри одного сервиса, а общие данные сводятся к идентификаторам. Плохая граница (по сущностям или техническим слоям) превращает каждую операцию в цепочку вызовов. Проверять границу можно по данным: сколько операций пересекают её и какие сервисы меняются вместе.

## Ключевые идеи

- Границы выбирают по бизнес-возможностям и поддоменам, а не по сущностям и не по слоям.
- Ограниченный контекст — область, где слова и модель данных имеют один смысл; один и тот же «товар» в каталоге, на складе и в биллинге — разные модели.
- Хороший сервис — большинство операций целиком внутри него.
- Между контекстами общими остаются идентификаторы и события, а не таблицы.
- Размер определяют команда и скорость изменения, а не строки кода.
- Совместные изменения сервисов (change coupling) — сигнал о неверной границе.
- Ошибку в границе дёшево исправить в монолите и дорого между сервисами.

## Минимальный пример

```python
from itertools import combinations
from collections import Counter

# Which services were changed by each pull request in the last quarter?
CHANGES = [
    {"orders", "payment"}, {"orders", "payment"}, {"orders", "payment", "stock"},
    {"catalog"}, {"catalog"}, {"catalog", "search"}, {"orders", "payment"},
    {"shipping"}, {"shipping"}, {"stock"}, {"orders", "payment"}, {"catalog"},
]

together = Counter()
alone = Counter()
for change in CHANGES:
    for s in change:
        alone[s] += 1
    for pair in combinations(sorted(change), 2):
        together[pair] += 1

for (a, b), n in together.most_common():
    share = n / min(alone[a], alone[b])
    print(f"{a}+{b}: changed together {n} times, {share:.0%} of the changes of the smaller one")
```

Вывод:

```text
orders+payment: changed together 5 times, 100% of the changes of the smaller one
orders+stock: changed together 1 times, 50% of the changes of the smaller one
payment+stock: changed together 1 times, 50% of the changes of the smaller one
catalog+search: changed together 1 times, 100% of the changes of the smaller one
```

## Когда применять, а когда нет

- ✅ Перед выделением первого сервиса и при пересмотре границ, если релизы блокируют друг друга.
- ✅ Чтобы объяснить команде, почему «сервис на таблицу» не работает.
- ❌ Как формула: подходит не каждой предметной области, и последнее слово за анализом реальных операций и изменений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | анализ границ на модели, ограниченные контексты, change coupling |
| [2. Продвинутая](advanced.ru.md) | стратегический DDD, карта контекстов, поддомены, паттерны отношений между контекстами |
| [3. Экспертная](expert.ru.md) | критерии размера, обратимость решений, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: что такое микросервисы](../01-what-are-microservices/overview.ru.md)
- Следующий модуль: 03 · Взаимодействие сервисов
- [Архитектурные стили: DDD и карта контекстов](../../../system-design/modules/11-architecture-styles/expert.ru.md)
- [Дизайн ПО](../../../software-design/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
