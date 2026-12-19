---
title: "Deployment и ReplicaSet"
lang: ru
track: kubernetes
kind: module
doc: overview
slug: 05-deployments
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [deployment, replicaset, rolling-update, rollback, scaling, rollout, strategy, revision]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-19
---

# Deployment и ReplicaSet

🌐 **Русский** · [English](overview.en.md)

## Коротко

Deployment описывает желаемое состояние приложения: образ, число реплик, стратегию обновления. ReplicaSet — объект, который его реализует: он следит, чтобы запущено было ровно нужное число одинаковых подов. Вы редактируете Deployment, а контроллер плавно создаёт новый ReplicaSet и переносит на него трафик (rolling update), сохраняя историю для отката. Это основной способ запускать stateless-приложения.

## Ключевые идеи

- **Deployment → ReplicaSet → Pod.** Deployment управляет ReplicaSet-ами, ReplicaSet — подами; при смене шаблона пода создаётся новый ReplicaSet.
- **Rolling update по умолчанию:** `maxSurge: 25%`, `maxUnavailable: 25%`; обновление идёт малыми шагами без простоя.
- **История ревизий.** Каждый старый ReplicaSet хранится (по умолчанию 10 ревизий) и позволяет откатиться: `kubectl rollout undo`.
- **Обновление запускает только изменение шаблона пода** (образ, переменные, метки шаблона); изменение `replicas` ничего не пересоздаёт.
- **Деплой может застрять,** например при неверном образе: старые поды продолжают работать, а Deployment ждёт `progressDeadlineSeconds` (600 с по умолчанию) и затем помечается `ProgressDeadlineExceeded`.
- **`selector` неизменяем** и должен совпадать с метками шаблона пода.
- **Стратегия `Recreate`** сначала останавливает все старые поды, потом запускает новые: простой неизбежен.

## Минимальный пример

Сначала подготовка (один раз): кластер kind `learn` ([как создать — модуль 03](../03-local-cluster-and-kubectl/overview.ru.md)) и namespace модуля.

```bash
kubectl config use-context kind-learn
kubectl create namespace learn-05
```

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 3
  selector:
    matchLabels:
      app: web
  template:
    metadata:
      labels:
        app: web
    spec:
      containers:
        - name: nginx
          image: nginx:1.28
          ports:
            - containerPort: 80
```

```text
$ kubectl -n learn-05 apply -f web.yaml
$ kubectl -n learn-05 set image deploy/web nginx=nginx:1.29
$ kubectl -n learn-05 rollout status deploy/web
deployment "web" successfully rolled out
```

## Когда применять, а когда нет

- ✅ Stateless-приложения: веб-серверы, API, воркеры.
- ✅ Нужны плавные обновления и быстрый откат.
- ❌ Приложения с состоянием и стабильными именами и дисками (БД): для них StatefulSet (модуль 12).
- ❌ Разовые и периодические задачи: Job и CronJob (модуль 12).
- ❌ Агент на каждой ноде: DaemonSet (модуль 12).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | манифест Deployment, ReplicaSet и `pod-template-hash`, масштабирование, обновление образа, `rollout status` и откат |
| [2. Продвинутая теория](advanced.ru.md) | как идёт rolling update по шагам, `maxSurge` и `maxUnavailable`, `Recreate`, история и `change-cause`, застрявший деплой и `progressDeadlineSeconds`, pause/resume, `rollout restart` |
| [3. Экспертная теория](expert.ru.md) | устройство контроллера и хэш шаблона, справочник полей Deployment, условия, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) с решениями |
| [5. Запускаемые примеры](code/examples/) | Deployment, стратегии обновления, история ревизий, перезапуск и неизменяемый selector и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | `bats tests` в папке `code/`: kubeconform и проверка в кластере kind |

## Связанные материалы

- Пререквизиты: [04 · Pod](../04-pods/overview.ru.md), [03 · kubectl](../03-local-cluster-and-kubectl/overview.ru.md)
- Дальше: [06 · Service и сеть](../06-services/overview.ru.md)
- Цикл согласования: [02 · Архитектура Kubernetes](../02-architecture/overview.ru.md)
- То же в других треках: [Фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md) — graceful shutdown при выкатке
- Другие контроллеры: [12 · Другие workload-ы](../12-workloads/overview.ru.md) — StatefulSet, DaemonSet, Job, CronJob
- Шаблоны и релизы: [13 · Helm](../13-helm/overview.ru.md), оверлеи: [14 · Kustomize](../14-kustomize/overview.ru.md); автомасштабирование: [15 · Автомасштабирование](../15-autoscaling/overview.ru.md)
- Логи, события и метрики: [16 · Наблюдаемость](../16-observability/overview.ru.md)
- Размещение подов на нодах: [18 · Планирование подов](../18-scheduling/overview.ru.md)
- Диагностика: [21 · Диагностика](../21-troubleshooting/overview.ru.md)
- [System design: архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- Аналог в Docker: [Docker · 06 Docker Compose](../../../docker/modules/06-compose/overview.ru.md)
- Перезапуск служб на одном хосте: [Linux: systemd](../../../linux/modules/11-systemd/overview.ru.md)
- Стратегии выкладки в CI/CD: [CI/CD: стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [Деплой без простоя](../../recipes/zero-downtime-deploy/overview.ru.md)
- [Быстрый цикл разработки](../../recipes/local-dev-loop/overview.ru.md)
