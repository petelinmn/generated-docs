---
title: "Мониторинг Kubernetes: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Мониторинг Kubernetes: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Роли service discovery

`node`, `pod`, `service`, `endpoints`, `endpointslice`, `ingress`. Роль определяет, какие `__meta_*` доступны. Prometheus нужны права RBAC на чтение этих объектов.

## Действия relabeling

`replace` (по умолчанию), `keep`, `drop`, `labelmap`, `labeldrop`, `labelkeep`, `hashmod`. `relabel_configs` применяется к целям до сбора, `metric_relabel_configs` — к рядам после.

## Расход и лимиты

CPU throttling виден по метрикам cAdvisor о периодах с ограничением, а OOM — по причине завершения контейнера в kube-state-metrics. Алерты по «проценту от лимита» без учёта throttling вводят в заблуждение.

## Справочник

| Метрика | Смысл |
|---|---|
| `kube_pod_status_phase` | фаза пода |
| `kube_pod_container_status_restarts_total` | рестарты |
| `kube_deployment_status_replicas_available` | доступные реплики |
| `container_memory_working_set_bytes` | рабочая память контейнера |
| `container_cpu_usage_seconds_total` | CPU контейнера |

## Подвохи

### Подвох 1. Метка `pod` как постоянный идентификатор

При каждом релизе появляются новые ряды; агрегируйте по приложению.

### Подвох 2. Все аннотации в метки (`labelmap`)

Кардинальность растёт вместе с чужими метками.

### Подвох 3. Prometheus без постоянного тома

История пропадает при перезапуске пода.

## Чек-лист code review

- [ ] Цели находятся автоматически
- [ ] Relabeling оставляет нужное
- [ ] Права RBAC минимальны
- [ ] Есть kube-state-metrics и node-exporter
- [ ] Хранение постоянное
- [ ] Мониторинг самого мониторинга

## Вопросы с собеседований

**1. Как Prometheus узнаёт о подах?**

<details><summary>Ответ</summary>

Через Kubernetes API.

</details>

**2. Что такое relabeling?**

<details><summary>Ответ</summary>

Преобразование меток целей и рядов.

</details>

**3. `relabel_configs` против `metric_relabel_configs`?**

<details><summary>Ответ</summary>

До сбора и после.

</details>

**4. Что даёт kube-state-metrics?**

<details><summary>Ответ</summary>

Состояние объектов API.

</details>

**5. А cAdvisor?**

<details><summary>Ответ</summary>

Расход ресурсов контейнерами.

</details>

**6. Подвох: заменяет ли metrics-server мониторинг?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Что такое ServiceMonitor?**

<details><summary>Ответ</summary>

Объект Operator с описанием целей.

</details>

**8. Что с метками `__*`?**

<details><summary>Ответ</summary>

Удаляются после relabeling.

</details>

**9. Как заметить OOM?**

<details><summary>Ответ</summary>

Причина завершения и рестарты.

</details>

**10. Кто мониторит Prometheus?**

<details><summary>Ответ</summary>

Внешняя проверка или второй экземпляр и watchdog-алерт.

</details>

## Шпаргалка

```text
kubernetes_sd -> __meta_* -> relabel_configs -> target labels
keep/drop/replace/labelmap
cAdvisor, node-exporter, kube-state-metrics
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Prometheus: kubernetes_sd_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#kubernetes_sd_config)
- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus Operator](https://prometheus-operator.dev/docs/getting-started/introduction/)
- [kube-state-metrics](https://github.com/kubernetes/kube-state-metrics)
- [Kubernetes: Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
