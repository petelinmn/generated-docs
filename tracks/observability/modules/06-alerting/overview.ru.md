---
title: "Алертинг"
lang: ru
track: observability
kind: module
doc: overview
slug: 06-alerting
part: 2
levels: [1, 2, 3, 4]
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Алертинг

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Правило алертинга** — это PromQL-выражение с выдержкой `for`; **Alertmanager** группирует срабатывания, подавляет лишние и отправляет их по маршрутам. Хороший алерт требует действия от человека.

## Ключевые идеи

- Алерт — это PromQL плюс выдержка
- Правила тестируются
- Alertmanager группирует и маршрутизирует
- Будят по симптомам
- Пропажу данных проверяют отдельно

## Минимальный пример

```bash
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus check rules rules.yml
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus test rules tests.yml
```

```text
Checking rules.yml
  SUCCESS: 2 rules found

Processing test file: tests.yml
  SUCCESS
```

## Когда это нужно

- **Алерт:** нужна реакция человека.
- **Дашборд или тикет:** всё остальное.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | правила и их тест |
| [2. Продвинутая](advanced.ru.md) | провал теста, маршруты |
| [3. Экспертная](expert.ru.md) | путь алерта, отсутствие данных, HA |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: трассировка](../07-distributed-tracing/overview.ru.md)
- [SLI, SLO и бюджет ошибок](../10-slo/overview.ru.md)
- [Расследование инцидентов](../15-incident-response/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
