---
title: "stern: логи нескольких подов"
lang: ru
track: kubernetes
kind: library
doc: overview
slug: stern
part: 2
levels: [1, 2, 3, 4]
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-19
---

# stern: логи нескольких подов

🌐 **Русский** · [English](overview.en.md)

> Инструмент: `stern` — одновременный просмотр логов нескольких подов и контейнеров Kubernetes по регулярному выражению или меткам.

## Коротко

`kubectl logs` показывает логи одного пода (или по метке, но с ограничениями). `stern` принимает **регулярное выражение для имени пода** и следит за всеми подходящими подами одновременно: каждая строка помечена именем пода и контейнера, а новые поды (например, после пересоздания Deployment) подхватываются автоматически. Версия в примерах: stern 1.35.0 (собран через `go install`, поэтому `stern --version` печатает `dev`), кластер kind, Kubernetes 1.37.0.

```console
$ stern --version
version: dev
```

## Ключевые идеи

- Аргумент — регулярное выражение для имени пода; `.` — все поды пространства имён.
- Выбор по меткам: `-l app=api`; по контейнеру: `-c` (включить) и `-E` (исключить).
- Фильтры строк: `-i` (включить) и `-e` (исключить), оба — регулярные выражения.
- По умолчанию читает лог в режиме `follow`; `--no-follow` печатает и завершается.
- Форматы вывода: `default`, `raw`, `json`, `extjson`, `ppextjson`, а также `--template` на Go-шаблонах.
- Новые поды подключаются автоматически; завершившиеся показываются строкой `-`.
- Сообщения `+`/`-` о подключении идут в stderr; логи — в stdout.

## Минимальный пример

`app.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
  namespace: learn-stern
  labels: {app: web}
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: app
          image: alpine:3.22
          command: ["sh", "-c", "i=0; while true; do i=$((i+1)); if [ $((i % 3)) -eq 0 ]; then echo \"ERROR request $i failed\"; else echo \"INFO request $i ok\"; fi; sleep 1; done"]
        - name: sidecar
          image: alpine:3.22
          command: ["sh", "-c", "while true; do echo \"sidecar heartbeat\"; sleep 2; done"]
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: api
  namespace: learn-stern
  labels: {app: api}
spec:
  replicas: 1
  selector:
    matchLabels: {app: api}
  template:
    metadata:
      labels: {app: api}
    spec:
      containers:
        - name: app
          image: alpine:3.22
          command: ["sh", "-c", "i=0; while true; do i=$((i+1)); echo \"api tick $i\"; sleep 1; done"]
```

```console
$ kubectl create namespace learn-stern
namespace/learn-stern created
$ kubectl apply -f app.yaml
deployment.apps/web created
deployment.apps/api created
$ kubectl -n learn-stern rollout status deploy/web --timeout=180s
deployment "web" successfully rolled out
$ kubectl -n learn-stern rollout status deploy/api --timeout=180s
deployment "api" successfully rolled out
$ sleep 10
```

```console
$ stern -n learn-stern web --no-follow --tail 2 2>&1 | sort
+ web-<hash>-c4qqh › app
+ web-<hash>-c4qqh › sidecar
+ web-<hash>-qzvpr › app
+ web-<hash>-qzvpr › sidecar
- web-<hash>-c4qqh › app
- web-<hash>-c4qqh › sidecar
- web-<hash>-qzvpr › app
- web-<hash>-qzvpr › sidecar
web-<hash>-c4qqh app INFO request 10 ok
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr app INFO request 10 ok
web-<hash>-qzvpr app INFO request 11 ok
web-<hash>-qzvpr sidecar sidecar heartbeat
web-<hash>-qzvpr sidecar sidecar heartbeat
```

## Когда использовать и когда нет

| Ситуация | Инструмент |
|---|---|
| Логи нескольких реплик одновременно | `stern` |
| Логи одного пода | `kubectl logs` |
| Поиск по логам за период, дашборды | система логирования (Loki, OpenSearch) |
| Интерактивная работа с кластером | k9s |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | запуск, выбор подов по имени и меткам, контейнеры |
| [2. Продвинутая теория](advanced.ru.md) | фильтры строк, форматы вывода, шаблоны, нескольких пространств имён |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes tools/stern level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes tools/stern level 6` |

## Связанные материалы

- [04 · Pod](../../modules/04-pods/overview.ru.md)
- [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md)
- [21 · Диагностика](../../modules/21-troubleshooting/overview.ru.md)
- [k9s](../k9s/overview.ru.md) — интерфейс в терминале с просмотром логов
