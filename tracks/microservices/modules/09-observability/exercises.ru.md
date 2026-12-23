---
title: "Упражнения: Наблюдаемость"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Наблюдаемость

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Перцентиль

**Задача:** Для списка длительностей `[10, 12, 11, 13, 500, 12, 11, 10, 14, 12]` вычислите среднее и p90 (значение на позиции `int(n*0.9)-1` в отсортированном списке).

**Ожидаемый результат:**

avg = 60.5, p90 = 14

<details><summary>Подсказка</summary>

Отсортируйте список; n = 10, индекс 8.

</details>

<details><summary>Решение</summary>

```python
lat = [10, 12, 11, 13, 500, 12, 11, 10, 14, 12]
s = sorted(lat)
avg = sum(lat) / len(lat)
p90 = s[int(len(s) * 0.9) - 1]
print(f"avg = {avg}, p90 = {p90}")
```

```text
avg = 60.5, p90 = 14
```

Один выброс (500) поднял среднее до 60,5, а p90 остался 14: на p90 хвост не виден, нужен p99 или максимум.

</details>

## 2. 🟡 Находка медленного спана

**Задача:** Дан список спанов (название, длительность). Выведите листовой спан с наибольшей длительностью.

**Ожидаемый результат:**

slowest: payment.charge 210

<details><summary>Подсказка</summary>

Исключите корневой и промежуточный спаны, возьмите максимум.

</details>

<details><summary>Решение</summary>

```python
spans = [("POST /orders", 300, False), ("orders.create", 280, False),
         ("stock.reserve", 40, True), ("payment.charge", 210, True)]   # (name, ms, is_leaf)
name, ms, _ = max((s for s in spans if s[2]), key=lambda s: s[1])
print("slowest:", name, ms)
```

```text
slowest: payment.charge 210
```

Родительские спаны включают время детей, поэтому медленное место ищут среди листьев.

</details>

## 3. 🔴 Что проверять в readiness

**Задача:** Сервис заказов зависит от базы и от внешнего сервиса рассылки писем. Что включить в liveness и readiness?

<details><summary>Подсказка</summary>

Подумайте, что произойдёт при сбое внешней зависимости.

</details>

<details><summary>Решение</summary>

**Liveness**: только состояние самого процесса (например, отвечает ли цикл обработки), без внешних вызовов: иначе сбой базы вызовет перезапуск всех экземпляров. **Readiness**: подключение к базе (без неё заказы не обрабатываются). Сервис рассылки в readiness не включают: его сбой не должен снимать заказы с трафика, письма обрабатываются отложенно с повтором ([06 · Устойчивость](../06-resilience/overview.ru.md)).

</details>
