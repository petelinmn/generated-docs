---
title: "03 · Свои ресурсы: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# 03 · Свои ресурсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-api-and-controllers/basics.ru.md), [CRD в треке Kubernetes](../../../kubernetes/modules/19-crd-and-operators/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Оператору «Лавки чая» нужен свой тип: пользователь должен описать магазин одним объектом, а не набором Deployment и Service. К концу модуля читатель умеет:

- описать CRD со схемой;
- задать значения по умолчанию и ограничения;
- включить `status`.

## Модель: бланк заявления

CRD — это бланк: какие графы есть, какие обязательны, что можно в них писать. **Custom resource** (CR) — заполненный бланк. Приёмная (API-сервер) не примет заполненный с ошибками, а исполнитель (контроллер) работает только с принятыми.

```mermaid
flowchart LR
  CRD["CRD: schema"] --> API["API server"]
  CR["TeaShop object"] -->|"validate, default"| API
  API --> E["etcd"]
  API --> C["operator"]
```

## Подготовка

API-сервер из [модуля 01](../01-api-and-controllers/basics.ru.md) и `kubectl`. Выводы получены на Kubernetes 1.38.

## Первый тип

Сохраните в `crd.yaml`:

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: teashops.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names:
    kind: TeaShop
    plural: teashops
    singular: teashop
    shortNames: [ts]
  versions:
    - name: v1
      served: true
      storage: true
      subresources:
        status: {}
      schema:
        openAPIV3Schema:
          type: object
          required: [spec]
          properties:
            spec:
              type: object
              required: [image]
              properties:
                image:
                  type: string
                replicas:
                  type: integer
                  minimum: 0
                  maximum: 10
                  default: 2
                tier:
                  type: string
                  enum: [free, paid]
                  default: free
            status:
              type: object
              properties:
                ready:
                  type: integer
```

И объект в `shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: main
spec:
  image: tea-shop:1.0
```

```bash
kubectl delete crd teashops.shop.example.com --ignore-not-found > /dev/null
kubectl apply -f crd.yaml
kubectl wait --for=condition=Established crd/teashops.shop.example.com
kubectl apply -f shop.yaml
kubectl get ts main -o jsonpath='{.spec}{"\n"}'
```

```text
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com created
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com condition met
teashop.shop.example.com/main created
{"image":"tea-shop:1.0","replicas":2,"tier":"free"}
```

Разбор:

- Имя CRD — `<plural>.<group>`.
- `Established` означает, что сервер начал обслуживать новый путь.
- `replicas` и `tier` не задавались: сервер подставил значения по умолчанию.
- `shortNames` позволяют писать `ts`.

## Проверки схемы

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: bad
spec:
  replicas: 50
  tier: gold
```

```bash
kubectl apply -f bad.yaml
```

```text
The TeaShop "bad" is invalid: 
* spec.replicas: Invalid value: 50: spec.replicas in body should be less than or equal to 10
* spec.tier: Unsupported value: "gold": supported values: "free", "paid"
* spec.image: Required value
```

Все три ошибки возвращаются сразу, и объект не сохраняется: контроллер не увидит неверных данных.

## Неизвестные поля

```bash
printf 'apiVersion: shop.example.com/v1\nkind: TeaShop\nmetadata:\n  name: typo\nspec:\n  image: x\n  replica: 3\n' > typo.yaml
kubectl apply -f typo.yaml 2>&1 | grep -o 'unknown field "[^"]*"'
kubectl apply -f typo.yaml --validate=ignore
kubectl get ts typo -o jsonpath='{.spec}{"\n"}'
```

```text
unknown field "spec.replica"
teashop.shop.example.com/typo created
{"image":"x","replicas":2,"tier":"free"}
```

Опечатка `replica` замечена проверкой клиента `kubectl`; при её отключении сервер молча **отсекает** поле, и остаётся значение по умолчанию.

## Статус

```bash
kubectl patch ts main --type=merge -p '{"status":{"ready":2}}'
kubectl get ts main -o jsonpath='status={.status}{"\n"}'
kubectl patch ts main --type=merge --subresource=status -p '{"status":{"ready":2}}'
kubectl get ts main -o jsonpath='status={.status} generation={.metadata.generation}{"\n"}'
```

```text
teashop.shop.example.com/main patched (no change)
status=
teashop.shop.example.com/main patched
status={"ready":2} generation=1
```

С включённым подресурсом `status` обычное изменение статуса игнорируется; его пишут отдельно, и `generation` при этом не растёт.

## Когда использовать

**CRD подходит**, когда объект описывает желаемое состояние и за ним следит контроллер.

**Не подходит** как база данных: размер объекта ограничен, а нагрузка ложится на etcd.

| Способ | Проверка | Права и watch |
|---|---|---|
| ConfigMap | нет | общие для всех ConfigMap |
| CRD | схема на сервере | отдельный тип |
| Aggregated API | произвольная, свой сервер | свой тип и хранилище |

## Попробуйте сами

<details>
<summary>Уберите `required: [spec]` и создайте объект без `spec`. Что сохранится?</summary>


Объект без `spec`: умолчания внутри отсутствующего объекта не применяются, пока у самого `spec` нет `default: {}`.


</details>

<details>
<summary>Что вернёт `kubectl explain teashop.spec`?</summary>


Описание полей из схемы: сервер публикует её в OpenAPI.


</details>

## Ошибки новичка

- ❌ Тип без ограничений → ✅ `required`, `enum`, `minimum`.
- ❌ Писать статус обычным обновлением → ✅ подресурс.
- ❌ Ждать ошибку на опечатку всегда → ✅ помнить об отсечении.
- ❌ Создавать CR сразу после CRD → ✅ ждать `Established`.

## Итоги

- CRD создаёт новый тип в API.
- Схема проверяет и дополняет объекты.
- Неизвестные поля отсекаются.
- `status` отделён.

**Дальше:** писать контроллер для своего типа вручную долго. Kubebuilder создаёт проект, CRD из Go-типов и каркас — [модуль 04 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Extend the Kubernetes API with CRDs](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/)
- [Custom resources](https://kubernetes.io/docs/concepts/extend-kubernetes/api-extension/custom-resources/)
- [Structural schemas](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#specifying-a-structural-schema)
