---
title: "Grafana"
lang: ru
track: observability
kind: module
doc: overview
slug: 04-grafana
part: 1
levels: [1, 2, 3, 4]
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-30
---

# Grafana

🌐 **Русский** · [English](overview.en.md)

> Модуль: Grafana как слой визуализации: источники данных, дашборды, панели, переменные и provisioning.

## Коротко

Grafana сама ничего не хранит о метриках: она **подключается к источникам данных** (Prometheus, Loki, Tempo, базы данных) и рисует запросы к ним в виде панелей на дашбордах. Дашборд — это JSON с панелями, запросами и переменными. Источники и дашборды можно описать файлами (provisioning) и хранить в Git, а не создавать вручную.

## Ключевые идеи

- Источник данных (data source) — подключение к хранилищу; у него есть `uid`, на который ссылаются дашборды.
- Панель = запрос + визуализация (`timeseries`, `stat`, `table`, `gauge`); дашборд — раскладка панелей.
- Переменные (`$service`) превращают дашборд в шаблон: список значений берётся запросом к источнику.
- Provisioning — файлы YAML и JSON, которые Grafana читает при старте: источники и дашборды становятся кодом.
- Всё управляется через HTTP API; для автоматизации используют токены сервисных аккаунтов.
- Дашборд — вид «сверху вниз»: сначала RED сервиса, затем подробности.
- Алерты и корреляция логов, метрик и трасс тоже живут в Grafana, но данные остаются в своих хранилищах.

## Минимальный пример

```yaml
# prov/datasources/ds.yaml
apiVersion: 1
datasources:
  - name: Prometheus
    uid: prom                      # a stable id that dashboards refer to
    type: prometheus
    access: proxy                  # Grafana's server queries the data source, not the browser
    url: http://learn-prom:9090
    isDefault: true
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Общий дашборд по метрикам, логам и трассам | Grafana |
| Разовый вопрос к метрикам | запрос в UI Prometheus |
| Дашборды как код | provisioning + Git |
| Отчёты для руководства с точными цифрами | BI-система |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск, источник данных, дашборд и панели |
| [2. Продвинутая теория](advanced.ru.md) | переменные, provisioning, API, права и безопасность |
| [3. Экспертная теория](expert.ru.md) | справочник, устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn observability 04-grafana level 5` |
| 6. Тесты | пока не созданы — `/learn observability 04-grafana level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [03 · PromQL](../03-promql/overview.ru.md), [02 · Prometheus](../02-prometheus/overview.ru.md)
- Трек: [Observability](../../overview.ru.md)
- Окружение: [Docker](../../../docker/overview.ru.md)
- Дальше: [05 · Логи](../05-logging/overview.ru.md)
- [09 · Визуализация (pandas)](../../../pandas/modules/09-visualization/overview.ru.md)
