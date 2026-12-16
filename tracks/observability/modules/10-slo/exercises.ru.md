---
title: "Упражнения: SLI, SLO и бюджет ошибок"
lang: ru
track: observability
kind: module
doc: exercises
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
status: draft
updated: 2026-12-16
---

# Упражнения: SLI, SLO и бюджет ошибок

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Расчёт

SLO 99.5%, 2 млн запросов. Сколько неудач можно?

<details><summary>Подсказка</summary>

Бюджет = 0.5%.

</details>

<details><summary>Решение</summary>

10 000.

</details>

## 2. Burn

Ошибок 3% при SLO 99.9%. За сколько сгорит бюджет 30 дней?

<details><summary>Подсказка</summary>

burn = 30.

</details>

<details><summary>Решение</summary>

За сутки: 30 / 30.

</details>

## 3. Задержка

Запишите SLI «быстрее 0.5 с».

<details><summary>Подсказка</summary>

Корзина `le="0.5"`.

</details>

<details><summary>Решение</summary>

```promql
sum(rate(http_request_duration_seconds_bucket{le="0.5"}[5m]))
  / sum(rate(http_request_duration_seconds_count[5m]))
```

</details>
