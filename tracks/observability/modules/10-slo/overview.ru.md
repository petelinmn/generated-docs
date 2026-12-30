---
title: "SLI, SLO и бюджет ошибок"
lang: ru
track: observability
kind: module
doc: overview
slug: 10-slo
part: 2
levels: [1, 2, 3, 4]
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# SLI, SLO и бюджет ошибок

🌐 **Русский** · [English](overview.en.md)

## Коротко

**SLI** — измеряемый показатель качества, **SLO** — его цель за окно, **бюджет ошибок** — допустимый объём неудач. Будить стоит, когда бюджет сгорает слишком быстро (**burn rate**).

## Ключевые идеи

- Измеряйте опыт пользователя
- Цель меньше 100%
- Бюджет управляет релизами
- Будит скорость расхода
- Два окна против шума

## Минимальный пример

```python
SLO = 0.999                       # 99.9% of requests succeed over 30 days
requests, failed = 12_000_000, 4_800

allowed = requests * (1 - SLO)
print(f"budget: {allowed:.0f} failed requests, used {failed / allowed:.0%}")
print(f"availability: {1 - failed / requests:.4%}")

for target in (0.99, 0.999, 0.9999):
    print(f"{target:.2%} -> {30 * 24 * 60 * (1 - target):7.1f} minutes of full outage per 30 days")

for error_ratio in (0.001, 0.006, 0.0144):
    burn = error_ratio / (1 - SLO)
    print(f"error ratio {error_ratio:.2%}: burn rate {burn:4.1f}, budget gone in {30 / burn:5.1f} days")
```

```text
budget: 12000 failed requests, used 40%
availability: 99.9600%
99.00% ->   432.0 minutes of full outage per 30 days
99.90% ->    43.2 minutes of full outage per 30 days
99.99% ->     4.3 minutes of full outage per 30 days
error ratio 0.10%: burn rate  1.0, budget gone in  30.0 days
error ratio 0.60%: burn rate  6.0, budget gone in   5.0 days
error ratio 1.44%: burn rate 14.4, budget gone in   2.1 days
```

## Когда это нужно

- **Нужно:** сервис с пользователями и дежурствами.
- **Рано:** прототип без пользователей.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | бюджет и burn rate |
| [2. Продвинутая](advanced.ru.md) | два окна и тест правил |
| [3. Экспертная](expert.ru.md) | несколько порогов, политика, задержка |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: Collector](../11-collector/overview.ru.md)
- [Расследование инцидентов](../15-incident-response/overview.ru.md)
- [Архитектура и system design: надёжность](../../../system-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
