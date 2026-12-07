---
title: "Упражнения: Потоковая обработка"
lang: ru
track: kafka
kind: module
doc: exercises
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Упражнения: Потоковая обработка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Сумма по клиенту

**Задача:** посчитайте сумму заказов каждого клиента из темы `orders`.

**Ожидаемый результат:** `{'ann': 740, 'bob': 900}`.

<details><summary>Подсказка</summary>

словарь по ключу.

</details>

<details><summary>Решение</summary>

```python
totals = {}
for key, order, _ in read_all("orders"):
    totals[key] = totals.get(key, 0) + order["total"]
print(totals)
```

```text
{'ann': 740, 'bob': 900}
```

</details>

## 2. Минутные окна

**Задача:** разложите метки `[5, 59, 60, 125]` (секунды) по минутным окнам.

**Ожидаемый результат:** `{0: 2, 60: 1, 120: 1}`.

<details><summary>Подсказка</summary>

начало окна — `t - t % 60`.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter

print(dict(Counter(t - t % 60 for t in [5, 59, 60, 125])))
```

```text
{0: 2, 60: 1, 120: 1}
```

</details>

## 3. Восстановление состояния

**Задача:** запишите счётчики в тему `counts` и восстановите из неё словарь.

**Ожидаемый результат:** последние значения по ключам.

<details><summary>Подсказка</summary>

это и есть changelog.

</details>

<details><summary>Решение</summary>

```python
produce("counts", [("ann", 1), ("bob", 1), ("ann", 2)])
restored = {key: value for key, value, _ in read_all("counts")}
print(restored)
```

```text
{'ann': 2, 'bob': 1}
```

</details>
