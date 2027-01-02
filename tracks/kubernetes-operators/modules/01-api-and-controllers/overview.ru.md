---
title: "01 · API и цикл согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 01-api-and-controllers
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2027-01-02
---

# 01 · API и цикл согласования

🌐 **Русский** · [English](overview.en.md)

> Kubernetes хранит объекты с желаемым состоянием, а контроллеры раз за разом приводят действительность в соответствие с ними. Оператор — это такой же контроллер, написанный для своего приложения.

## Коротко

Модуль разбирает устройство объектов API, разделение `spec` и `status`, цикл согласования и то, чем управление по уровню отличается от реакции на события.

## Ключевые идеи

- API-сервер только хранит и проверяет объекты.
- `spec` — чего хотят, `status` — что есть.
- Контроллер сравнивает состояние, а не обрабатывает историю событий.
- `resourceVersion` не даёт затереть чужое изменение.
- Согласование должно быть идемпотентным.

## Минимальный пример

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
  labels:
    app: shop
spec:
  replicas: 3
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```bash
kubectl delete deployment shop --ignore-not-found > /dev/null
kubectl apply -f shop.yaml
kubectl get deployment shop -o jsonpath='spec.replicas={.spec.replicas} generation={.metadata.generation}{"\n"}'
kubectl get deployment shop -o jsonpath='status={.status}{"\n"}'
kubectl get pods
```

```text
deployment.apps/shop created
spec.replicas=3 generation=1
status={}
No resources found in default namespace.
```

Объект сохранён, а подов нет: на этом сервере не запущены контроллеры.

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Развернуть приложение из готовых объектов | Helm, Kustomize, GitOps |
| Автоматизировать эксплуатацию: бэкапы, переключения, создание арендаторов | оператор |
| Проверять и менять чужие объекты при создании | политики или webhook |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | объекты, `spec` и `status`, уровневая модель управления |
| [2. Продвинутая теория](advanced.ru.md) | `generation`, конфликты версий, server-side apply, финализаторы |
| [3. Экспертная теория](expert.ru.md) | путь запроса, watch и `resourceVersion`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 01-api-and-controllers level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 01-api-and-controllers level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Архитектура Kubernetes](../../../kubernetes/modules/02-architecture/overview.ru.md)
- [Deployment](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
