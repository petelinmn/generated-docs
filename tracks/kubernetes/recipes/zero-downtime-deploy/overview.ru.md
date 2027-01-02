---
title: "Деплой без простоя"
lang: ru
track: kubernetes
kind: recipe
doc: overview
slug: zero-downtime-deploy
part: 2
levels: [1, 2, 3, 4]
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Деплой без простоя

🌐 **Русский** · [English](overview.en.md)

> Рецепт: обновление приложения в Kubernetes без потерянных запросов — RollingUpdate без недоступных подов, readiness probe, пауза перед завершением и PodDisruptionBudget.

## Коротко

Rolling update заменяет поды постепенно, но сам по себе не гарантирует отсутствие простоя. Нужны: `maxUnavailable: 0` (старый под не удаляется, пока новый не готов), readiness probe (иначе «готовым» считается только что запущенный контейнер), `preStop`-пауза (пока под убирают из Service, он продолжает обслуживать запросы) и корректная обработка SIGTERM. PodDisruptionBudget защищает от одновременного выселения при обслуживании узлов. Проверено под нагрузкой в kind, Kubernetes 1.37.0.

## Ключевые идеи

- Без readiness probe Kubernetes считает под готовым сразу после старта контейнера.
- `maxUnavailable: 0` и `maxSurge: 1` держат полную мощность во время обновления.
- Удаление пода из Service и отправка SIGTERM происходят параллельно, поэтому нужна пауза.
- PDB ограничивает добровольные прерывания (eviction, drain), но не сбои.
- Неудачное обновление не убирает старые поды; откат — `kubectl rollout undo`.

## Минимальный пример

`good.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 3
  minReadySeconds: 3
  strategy:
    rollingUpdate: {maxSurge: 1, maxUnavailable: 0}
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      terminationGracePeriodSeconds: 30
      containers:
        - name: web
          image: nginx:1.28
          command: ["sh", "-c", "sleep 5; exec nginx -g 'daemon off;'"]
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
          lifecycle:
            preStop:
              # keep serving while the endpoint is removed from the Service
              exec:
                command: ["sleep", "5"]
```

```console
$ kubectl -n learn-rzd apply -f good.yaml -f service.yaml > /dev/null
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s > /dev/null
$ kubectl -n learn-rzd apply -f load.yaml > /dev/null && kubectl -n learn-rzd wait --for=condition=ready pod/load --timeout=60s > /dev/null
$ sleep 3
$ kubectl -n learn-rzd set image deployment/web web=nginx:1.29
deployment.apps/web image updated
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ sleep 8
$ kubectl -n learn-rzd logs load | sort | uniq -c
    345 ok
$ kubectl -n learn-rzd delete pod load --wait=true > /dev/null; kubectl -n learn-rzd delete deployment web --wait=true > /dev/null
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Stateless-сервис за Service | RollingUpdate, как здесь |
| Две версии не могут работать вместе | Recreate (с простоем) или миграции в два шага |
| Нужна проверка новой версии на части трафика | canary |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стратегия RollingUpdate, readiness probe, проверка под нагрузкой |
| [2. Продвинутая теория](advanced.ru.md) | preStop и корректное завершение, PodDisruptionBudget, откат |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes recipes/zero-downtime-deploy level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes recipes/zero-downtime-deploy level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [05 · Deployment и ReplicaSet](../../modules/05-deployments/overview.ru.md)
- [11 · Probes и ресурсы](../../modules/11-probes-and-resources/overview.ru.md)
- [06 · Services](../../modules/06-services/overview.ru.md)
- [Canary и blue-green](../canary-deployment/overview.ru.md)
