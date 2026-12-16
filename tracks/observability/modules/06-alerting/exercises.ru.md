---
title: "Упражнения: алертинг"
lang: ru
track: observability
kind: module
doc: exercises
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
status: draft
updated: 2026-12-16
---

# Упражнения: алертинг

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Новое правило

Алерт: p95 задержки выше 1 секунды 10 минут.

<details><summary>Подсказка</summary>

`histogram_quantile`.

</details>

<details><summary>Решение</summary>

```yaml
expr: histogram_quantile(0.95, sum by (le) (rate(http_request_duration_seconds_bucket[5m]))) > 1
for: 10m
```

</details>

## 2. Отсутствие

Алерт, если метрика `up` для job `api` исчезла.

<details><summary>Подсказка</summary>

`absent`.

</details>

<details><summary>Решение</summary>

```yaml
expr: absent(up{job="api"})
for: 5m
```

</details>

## 3. Маршрут

Отправьте `team="web"` отдельному получателю.

<details><summary>Подсказка</summary>

Дочерний маршрут.

</details>

<details><summary>Решение</summary>

```yaml
- matchers: ['team="web"']
  receiver: web-team
```
И объявите `web-team` в `receivers`.

</details>
