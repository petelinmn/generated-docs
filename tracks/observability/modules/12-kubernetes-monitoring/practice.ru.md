---
title: "Практикум: Мониторинг Kubernetes"
lang: ru
track: observability
kind: module
doc: practice
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Практикум: Мониторинг Kubernetes

🌐 **Русский** · [English](practice.en.md)

Relabeling целей как при обнаружении подов; кластер не нужен: цели берутся из файла. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Docker, Python 3.13+. Порт 19090 должен быть свободен.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
W=$(pwd -W 2>/dev/null || pwd)          # путь к папке в виде, понятном Docker
```

## Часть 1. Цели и правила relabeling

`pods.json`:

```bash
cat > pods.json <<'EOF'
[
  {"targets": ["10.0.0.1:8080"], "labels": {
    "__meta_kubernetes_namespace": "shop", "__meta_kubernetes_pod_name": "api-7d9f-x1",
    "__meta_kubernetes_pod_label_app": "api", "__meta_kubernetes_pod_annotation_prometheus_io_scrape": "true"}},
  {"targets": ["10.0.0.2:8080"], "labels": {
    "__meta_kubernetes_namespace": "shop", "__meta_kubernetes_pod_name": "web-5c4b-p9",
    "__meta_kubernetes_pod_label_app": "web", "__meta_kubernetes_pod_annotation_prometheus_io_scrape": "false"}}
]
EOF
```

`prometheus.yml`:

```bash
cat > prometheus.yml <<'EOF'
scrape_configs:
  - job_name: pods
    file_sd_configs:                     # stands in for kubernetes_sd_configs: role: pod
      - files: [/w/pods.json]
    relabel_configs:
      - source_labels: [__meta_kubernetes_pod_annotation_prometheus_io_scrape]
        regex: "true"
        action: keep
      - source_labels: [__meta_kubernetes_namespace]
        target_label: namespace
      - source_labels: [__meta_kubernetes_pod_name]
        target_label: pod
      - source_labels: [__meta_kubernetes_pod_label_app]
        target_label: app
EOF
```

`targets.py`:

```bash
cat > targets.py <<'EOF'
import json, sys

data = json.load(sys.stdin)["data"]
for target in data["activeTargets"]:
    print("kept:   ", json.dumps(target["labels"], sort_keys=True))
for target in data["droppedTargets"]:
    print("dropped:", target["discoveredLabels"]["__meta_kubernetes_pod_name"])
EOF
```

```bash
docker run -d --name learn-prom -p 127.0.0.1:19090:9090 -v "$W:/w:ro" prom/prometheus:v3.17.0 --config.file=/w/prometheus.yml > /dev/null
until curl -sf http://127.0.0.1:19090/-/ready > /dev/null; do sleep 1; done; echo ready
sleep 10
curl -s http://127.0.0.1:19090/api/v1/targets | python targets.py
```

```text
ready
kept:    {"app": "api", "instance": "10.0.0.1:8080", "job": "pods", "namespace": "shop", "pod": "api-7d9f-x1"}
dropped: web-5c4b-p9
```

**Проверка:** Под без разрешающей аннотации отброшен, служебные метки превращены в обычные.

## Убрать за собой

```bash
docker rm -f -v learn-prom
deactivate
cd .. && rm -r obs-practice
```

## Связанные материалы

- [Мониторинг Kubernetes](overview.ru.md)
