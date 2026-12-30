---
title: "Потоковая обработка: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink и Spark Structured Streaming (по документации)"
status: draft
updated: 2026-12-30
---

# Потоковая обработка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-data-pipelines/overview.ru.md), [Kafka](../../../kafka/overview.ru.md) полезна · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» показывает на экране продажи за каждые пять минут. Мобильное приложение курьера отправляет события, когда появляется связь: продажа в 12:02 может прийти в 12:12. В какую пятиминутку её записать и можно ли уже считать итог 12:00–12:05 окончательным?

К концу модуля читатель может объяснить окна и водяные знаки и выбрать допустимое опоздание.

## Модель

Почтовые бюллетени на выборах: считают по дате отправки, а не получения, но в какой-то момент объявляют, что приём закрыт. Позже пришедшее не учитывают или учитывают отдельно.

```mermaid
flowchart LR
  E["events, out of order"] --> W["assign window by event time"] --> S["keep state"] --> C{"watermark passed window end?"}
  C -->|yes| O["emit result"]
  C -->|no| S
```

## Основные понятия

**Событие** — факт с моментом, когда он произошёл.

**Время события** (event time) и **время обработки** (processing time) — когда произошло и когда дошло.

**Окно** — отрезок, по которому считают итог. **Переворачивающееся** (tumbling) — идут встык без пересечений.

**Водяной знак** (watermark) — оценка: событий с временем раньше этой отметки больше не будет. Обычно максимальное виденное время минус допустимое опоздание.

**Состояние** — промежуточные суммы открытых окон, которые движок хранит.

**Опоздавшее событие** — пришло после закрытия своего окна.

## Один поток, разное терпение

Семь событий, окна по пять минут. Событие со временем 4 приходит на 7-й минуте, со временем 2 — на 12-й.

```python
from collections import defaultdict

# (event time, arrival time, amount) in minutes; arrival order is what the stream sees
events = [(1, 1, 10), (3, 3, 5), (6, 6, 7), (4, 7, 20), (11, 11, 1), (2, 12, 100), (16, 16, 3)]
SIZE = 5

def run(allowed_lateness):
    windows, closed, dropped, watermark = defaultdict(int), [], [], 0
    for event_time, _, amount in events:
        start = event_time // SIZE * SIZE
        if start + SIZE <= watermark:
            dropped.append((event_time, amount))
        else:
            windows[start] += amount
        watermark = max(watermark, event_time - allowed_lateness)
        for s in sorted(windows):
            if s + SIZE <= watermark:
                closed.append((s, windows.pop(s)))
    print(f"lateness {allowed_lateness}: closed {closed}, open {dict(windows)}, dropped {dropped}")

for lateness in (0, 3, 10):
    run(lateness)

by_arrival = defaultdict(int)
for _, arrival, amount in events:
    by_arrival[arrival // SIZE * SIZE] += amount
print("by arrival time:", dict(by_arrival))
```

```text
lateness 0: closed [(0, 15), (5, 7), (10, 1)], open {15: 3}, dropped [(4, 20), (2, 100)]
lateness 3: closed [(0, 35), (5, 7)], open {10: 1, 15: 3}, dropped [(2, 100)]
lateness 10: closed [(0, 135)], open {5: 7, 10: 1, 15: 3}, dropped []
by arrival time: {0: 15, 5: 27, 10: 101, 15: 3}
```

Разбор:

- Без ожидания окно 0–5 закрылось, как только пришло событие с временем 6: итог 15, два события потеряны.
- С ожиданием 3 минуты успело событие «4»: итог 35, потеряно только сильно опоздавшее.
- С ожиданием 10 учтено всё, окно 0–5 даёт 135, но опубликовано только оно: остальные ещё открыты.
- Группировка по времени прихода даёт третью картину: 101 в окне 10–15, хотя 100 из них — продажа из начала часа.

Правильного значения ожидания не существует: это договорённость между свежестью и полнотой. Выбирают его по измеренному распределению задержек.

## Что делать с опоздавшими

| Вариант | Следствие |
|---|---|
| отбросить | итоги занижены, это нужно измерять |
| отправить в отдельный поток | можно досчитать позже |
| обновить уже выданный итог | получатель должен принимать исправления |
| пересчитать пакетом ночью | два кода, зато точный итог |

## Когда что использовать

| Нужно | Подход |
|---|---|
| простая реакция на каждое событие | потребитель [Kafka](../../../kafka/overview.ru.md) |
| окна, состояние, соединения | Flink, Spark Structured Streaming, Kafka Streams |
| обновление раз в несколько минут | микропакеты по расписанию |
| суточный отчёт | пакет |

## Попробуйте сами

<details>
<summary>Увеличьте размер окна до 15.</summary>

Опоздавших станет меньше: событие «2» чаще попадает в ещё открытое окно, но итог придётся ждать дольше.

</details>

<details>
<summary>Добавьте событие со временем 100 в середину списка.</summary>

Водяной знак прыгнет вперёд, и все следующие «обычные» события окажутся опоздавшими. Часы устройства нельзя принимать на веру.

</details>

<details>
<summary>Продублируйте событие в списке.</summary>

Сумма вырастет дважды: нужна дедупликация по идентификатору.

</details>

## Ошибки новичка

- ❌ Считать по времени прихода и называть это продажами за период.
- ❌ Не измерять долю опоздавших.
- ❌ Состояние без срока жизни.
- ❌ Считать, что события уникальны и упорядочены.

## Итоги

- Окна режут бесконечный поток.
- Водяной знак решает, когда выдавать итог.
- Опоздавшие требуют явной политики.
- Поток оправдан только нуждой в скорости.

**Дальше:** где хранить и события, и итоги дёшево и надёжно — [модуль 09](../09-data-lake-and-lakehouse/overview.ru.md). Виды окон — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Observability](../../../observability/overview.ru.md)

## Источники

- [Flink: Timely stream processing](https://nightlies.apache.org/flink/flink-docs-stable/docs/concepts/time/)
- [Spark: Structured Streaming programming guide](https://spark.apache.org/docs/latest/streaming/index.html)
