---
title: "Несколько регионов и стоимость"
lang: ru
track: microservices
kind: module
doc: overview
slug: 18-multi-region-and-cost
part: 3
levels: [1, 2, 3, 4]
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Несколько регионов и стоимость

🌐 **Русский** · [English](overview.en.md)

## Коротко

Один регион — одна точка отказа и далёкая задержка для удалённых пользователей. Несколько регионов приближают систему к пользователям и переживают отказ региона, но платой становятся репликация данных с риском потерь, сложная согласованность и рост стоимости. Модуль учит оценивать эти компромиссы: где нужна активная работа сразу в нескольких регионах, где достаточно резерва, и во что это обходится.

## Ключевые идеи

- Регион — отдельная площадка; отказ региона — редкий, но реальный сценарий.
- Несколько регионов уменьшают задержку для удалённых пользователей и повышают устойчивость.
- Active-active обслуживает трафик везде; active-passive держит резерв, который простаивает.
- Асинхронная репликация быстра, но при отказе теряет последние записи (RPO).
- Синхронная репликация не теряет данные, но каждая запись ждёт удалённый регион.
- Требования к размещению данных (закон) ограничивают, где хранить данные пользователей.
- Стоимость растёт с числом регионов, трафиком между ними и простаивающими резервами.

## Минимальный пример

```python
# Multi-region latency and failover: nearest region wins; when it fails, users pay a latency penalty.
RTT_MS = {("eu", "eu"): 10, ("eu", "us"): 110, ("eu", "asia"): 220, ("us", "us"): 10, ("us", "eu"): 110, ("us", "asia"): 180,
          ("asia", "asia"): 10, ("asia", "eu"): 220, ("asia", "us"): 180}

def serve(user_region, regions_up):
    best = min(regions_up, key=lambda r: RTT_MS[(user_region, r)])
    return best, RTT_MS[(user_region, best)]

print("all regions up, asia user:", serve("asia", ["eu", "us", "asia"]))
print("asia down, asia user      :", serve("asia", ["eu", "us"]))
print("only eu left, us user     :", serve("us", ["eu"]))
print("single region (eu), asia  :", serve("asia", ["eu"]))
```

Вывод:

```text
all regions up, asia user: ('asia', 10)
asia down, asia user      : ('us', 180)
only eu left, us user     : ('eu', 110)
single region (eu), asia  : ('eu', 220)
```

## Когда применять, а когда нет

- ✅ Пользователи по всему миру и задержка критична.
- ✅ Требование доступности выше, чем даёт один регион.
- ❌ Не разворачивать несколько регионов «на всякий случай»: стоимость и сложность.
- ❌ Не хранить персональные данные там, где это запрещено законом.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | задержка и отказоустойчивость, репликация, стоимость на моделях |
| [2. Продвинутая](advanced.ru.md) | active-active и active-passive, маршрутизация, согласованность, резидентность данных, FinOps |
| [3. Экспертная](expert.ru.md) | подвохи, расщепление мозга, стоимость трафика, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: антипаттерны](../17-antipatterns/overview.ru.md)
- Следующий модуль: [19 · Разбор системы целиком](../19-case-study/overview.ru.md)
- [Репликация в распределённых системах](../../../distributed-systems/overview.ru.md)
- [System design](../../../system-design/overview.ru.md)
- [Облако](../../../cloud/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
