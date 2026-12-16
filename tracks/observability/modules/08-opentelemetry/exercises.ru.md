---
title: "Упражнения: OpenTelemetry"
lang: ru
track: observability
kind: module
doc: exercises
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
status: draft
updated: 2026-12-16
---

# Упражнения: OpenTelemetry

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. UpDownCounter

Считайте число активных заказов.

<details><summary>Подсказка</summary>

Значение может убывать.

</details>

<details><summary>Решение</summary>

```python
active = meter.create_up_down_counter("shop.orders.active")
active.add(1); active.add(-1)
```

</details>

## 2. Имя сервиса

Задайте имя без правки кода.

<details><summary>Подсказка</summary>

Переменная окружения.

</details>

<details><summary>Решение</summary>

```bash
OTEL_SERVICE_NAME=checkout python app.py
```

</details>

## 3. Убрать атрибут

Как не допустить `user_id` в метрике?

<details><summary>Подсказка</summary>

View.

</details>

<details><summary>Решение</summary>

```python
View(instrument_name="shop.orders", attribute_keys={"status"})
```

</details>
