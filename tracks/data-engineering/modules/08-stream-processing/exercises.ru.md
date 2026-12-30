---
title: "Упражнения: Потоковая обработка"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink и Spark Structured Streaming (по документации)"
status: draft
updated: 2026-12-30
---

# Упражнения: Потоковая обработка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Задержки

**Задача:** вывести задержку каждого события.

**Ожидаемый результат:** максимум 10.

<details><summary>Подсказка</summary>

`arrival - event_time`.

</details>

<details><summary>Решение</summary>

```python
print([arrival - event_time for event_time, arrival, _ in events])
```

</details>

## 2. 🟡 Скользящие окна

**Задача:** окна размером 10 с шагом 5.

**Ожидаемый результат:** событие входит в два окна.

<details><summary>Подсказка</summary>

Два старта на событие.

</details>

<details><summary>Решение</summary>

```python
totals = defaultdict(int)
for event_time, _, amount in events:
    last = event_time // 5 * 5
    for start in (last - 5, last):
        totals[start] += amount
print(dict(sorted(totals.items())))
```

</details>

## 3. 🔴 Сессии

**Задача:** объединить времена в сессии с паузой больше 3.

**Ожидаемый результат:** `[[1, 2, 3, 4, 6], [11], [16]]`.

<details><summary>Подсказка</summary>

Отсортировать.

</details>

<details><summary>Решение</summary>

```python
times = sorted(t for t, _, _ in events)
sessions = [[times[0]]]
for t in times[1:]:
    if t - sessions[-1][-1] > 3:
        sessions.append([])
    sessions[-1].append(t)
print(sessions)
```

</details>
