---
title: "Мониторинг Kubernetes"
lang: ru
track: observability
kind: module
doc: overview
slug: 12-kubernetes-monitoring
part: 3
levels: [1, 2, 3, 4]
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Мониторинг Kubernetes

🌐 **Русский** · [English](overview.en.md)

## Коротко

Поды появляются и исчезают, поэтому Prometheus находит цели через **service discovery** и преобразует их **relabeling**. Состояние объектов даёт **kube-state-metrics**, расход ресурсов — cAdvisor и node-exporter.

## Ключевые идеи

- Цели обнаруживаются сами
- Relabeling решает, что собирать
- Три главных источника метрик
- Operator описывает цели объектами
- Следите за кардинальностью

## Минимальный пример

```bash
docker run -d --rm --name learn-prom -p 127.0.0.1:19090:9090 -v "$(pwd -W):/w:ro" prom/prometheus --config.file=/w/prometheus.yml >/dev/null
sleep 12
curl -s http://127.0.0.1:19090/api/v1/targets | python targets.py
docker stop learn-prom >/dev/null
```

```text
kept:    {"app": "api", "instance": "10.0.0.1:8080", "job": "pods", "namespace": "shop", "pod": "api-7d9f-x1"}
dropped: web-5c4b-p9
```

## Когда это нужно

- **Нужно:** любой рабочий кластер.
- **Управляемый вариант:** сервисы мониторинга облака.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | relabeling на примере |
| [2. Продвинутая](advanced.ru.md) | источники, Operator, алерты |
| [3. Экспертная](expert.ru.md) | роли discovery, действия, лимиты |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: масштаб и стоимость](../13-scaling-and-cost/overview.ru.md)
- [OpenTelemetry Collector](../11-collector/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)
- [Облака](../../../cloud/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
