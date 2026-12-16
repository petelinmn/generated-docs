---
title: "Упражнения: масштаб и стоимость"
lang: ru
track: observability
kind: module
doc: exercises
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
status: draft
updated: 2026-12-16
---

# Упражнения: масштаб и стоимость

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Расчёт

100 000 рядов, интервал 30 с. Сколько сэмплов в секунду?

<details><summary>Подсказка</summary>

Деление.

</details>

<details><summary>Решение</summary>

Около 3333.

</details>

## 2. Удаление

Отбросьте метрики `go_gc_.*`.

<details><summary>Подсказка</summary>

`drop`.

</details>

<details><summary>Решение</summary>

```yaml
metric_relabel_configs:
  - source_labels: [__name__]
    regex: go_gc_.*
    action: drop
```

</details>

## 3. Замена метки

Вместо `path` нужно что?

<details><summary>Подсказка</summary>

Шаблон.

</details>

<details><summary>Решение</summary>

Метка `route` с шаблоном маршрута; конкретный путь — в логе и span.

</details>
