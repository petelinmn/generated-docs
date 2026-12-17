---
title: "03 · Раскатка orders-api: HPA, PDB и пробы"
lang: ru
track: kubernetes
kind: code-review
doc: task
slug: 03-orders-api-rollout
part: 3
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 03 · Раскатка orders-api: HPA, PDB и пробы 🔴

🌐 **Русский** · [English](03-orders-api-rollout.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Манифест сервиса `orders-api` для продакшена: Deployment, HorizontalPodAutoscaler и PodDisruptionBudget. Сервису нужны минимум 3 пода, под нагрузкой — до 10.

Требования:

- Автоскейлер масштабирует сервис по загрузке CPU (цель — 70% от запроса).
- Каждое `kubectl apply` не должно сбрасывать число реплик, выбранное автоскейлером.
- Обновление не снижает доступность: ни одного пода не убирают, пока нет нового готового.
- Администратор может освободить узел (`kubectl drain`): подов остаётся не меньше двух.
- Если база данных недоступна, поды выходят из Service, но **не перезапускаются** (перезапуск не лечит базу).

## Код

`manifest.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: orders-api
spec:
  replicas: 3
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxUnavailable: 100%
      maxSurge: 0
  selector:
    matchLabels:
      app: orders-api
  template:
    metadata:
      labels:
        app: orders-api
    spec:
      containers:
        - name: api
          image: registry.example.com/orders-api:2.4.0
          ports:
            - containerPort: 8080
          readinessProbe:
            httpGet:
              path: /ready
              port: 8080
          livenessProbe:
            httpGet:
              path: /ready
              port: 8080
            periodSeconds: 5
            failureThreshold: 1
---
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: orders-api
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: orders-api
  minReplicas: 3
  maxReplicas: 10
  metrics:
    - type: Resource
      resource:
        name: cpu
        target:
          type: Utilization
          averageUtilization: 70
---
apiVersion: policy/v1
kind: PodDisruptionBudget
metadata:
  name: orders-api
spec:
  minAvailable: 3
  selector:
    matchLabels:
      app: orders-api
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер и 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 6 · важно · `replicas` в Deployment, которым управляет HPA**

Каждый `kubectl apply` возвращает число реплик к `3`, даже если автоскейлер поднял их до `9` под нагрузкой: сервис теряет две трети мощности посреди пика. Когда реплик управляет HPA, поле `spec.replicas` из манифеста убирают; тогда `apply` его не трогает.

**Комментарий к PR:** «Убери `replicas` из манифеста»

</details>

<details><summary>Проблема 2</summary>

**Строка 10 · важно · обновление убирает все поды сразу**

С `maxUnavailable: 100%` и `maxSurge: 0` Deployment останавливает все старые поды до запуска новых: во время каждого релиза сервис недоступен. Требование — не убирать, пока нет нового готового: `maxUnavailable: 0` и `maxSurge: 1`.

**Комментарий к PR:** «Нужны `maxUnavailable: 0` и `maxSurge: 1`»

</details>

<details><summary>Проблема 3</summary>

**Строка 33 · важно · liveness-проба зависит от базы и срабатывает после первого промаха**

Проба живости ходит на `/ready`, а он проверяет базу данных. Когда база недоступна, все поды разом перестают отвечать и все перезапускаются, при этом база от перезапуска не оживает, а после её возвращения сервис ещё долго прогревается. Живость проверяют лёгким адресом, не зависящим от внешних систем (`/healthz`), а `failureThreshold: 1` с периодом 5 секунд убивает под при любой секундной задержке: порог ставят не меньше 3.

**Комментарий к PR:** «Проба живости: `/healthz` и `failureThreshold: 3`»

</details>

<details><summary>Проблема 4</summary>

**Строка 52 · блокер · HPA по загрузке CPU, а у подов нет запроса CPU**

Утилизация — это использование, делённое на `requests.cpu`. Если запроса нет, HPA не может посчитать процент: в статусе будет `<unknown>`, событие `failed to get cpu utilization: missing request for cpu`, и масштабирование не работает вообще, хотя манифест валиден. Нужны `resources.requests.cpu` (и memory для планировщика) в контейнере.

**Комментарий к PR:** «Блокер: добавь `requests.cpu`, иначе HPA не работает»

</details>

<details><summary>Проблема 5</summary>

**Строка 60 · важно · `minAvailable` равен числу реплик**

При трёх репликах и `minAvailable: 3` ни один под нельзя выселить: `kubectl drain` зависает навсегда, обновление узлов и автоскейлер кластера блокируются. Требование — после освобождения узла остаётся не меньше двух подов: `minAvailable: 2` (или `maxUnavailable: 1`).

**Комментарий к PR:** «Поставь `minAvailable: 2`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 45.** `minReplicas: 3` совпадает с числом реплик в Deployment, но это не ошибка: минимум автоскейлера задаётся здесь, и именно это значение в требованиях. Ошибка — только в самом поле `replicas` у Deployment.

</details>

<details><summary>Замечания вне счёта</summary>

Для трёх реплик стоит добавить `topologySpreadConstraints`, чтобы поды не оказались на одном узле, а `terminationGracePeriodSeconds` и `preStop` помогли бы плавно закрывать соединения.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/orders-api-rollout/manifest.yaml](code/fixed/orders-api-rollout/manifest.yaml), [code/tests/orders-api-rollout.bats](code/tests/orders-api-rollout.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/orders-api-rollout.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Deployment и ReplicaSet](../modules/05-deployments/overview.ru.md)
- [Probes и ресурсы](../modules/11-probes-and-resources/overview.ru.md)
- [Автомасштабирование](../modules/15-autoscaling/overview.ru.md)
- [Планирование подов](../modules/18-scheduling/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Kubernetes: Horizontal Pod Autoscaling](https://kubernetes.io/docs/tasks/run-application/horizontal-pod-autoscale/)
- [Kubernetes: Specifying a Disruption Budget](https://kubernetes.io/docs/tasks/run-application/configure-pdb/)
- [Kubernetes: Deployment (rolling update)](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/#rolling-update-deployment)
- [Kubernetes: Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/)

</details>
