---
title: "03 · Свои ресурсы"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 03-custom-resources
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 03 · Свои ресурсы

🌐 **Русский** · [English](overview.en.md)

> CustomResourceDefinition (CRD) добавляет в API Kubernetes новый тип. Схема в CRD проверяет объекты на сервере ещё до того, как их увидит контроллер.

## Коротко

Модуль разбирает описание CRD, структурную схему, значения по умолчанию, подресурсы, правила CEL и версии.

## Ключевые идеи

- CRD регистрирует тип; CR — объект этого типа.
- Схема обязательна, неизвестные поля отсекаются.
- Проверки и умолчания выполняет API-сервер.
- `status` включают как подресурс.
- Хранится одна версия, обслуживаться могут несколько.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Желаемое состояние, которое исполняет контроллер | CRD |
| Простые настройки приложения | ConfigMap |
| Большие объёмы данных, частые записи | база данных, не API Kubernetes |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | CRD, схема, значения по умолчанию, `status` |
| [2. Продвинутая теория](advanced.ru.md) | правила CEL, неизменяемые поля, `scale`, столбцы, версии |
| [3. Экспертная теория](expert.ru.md) | отсечение полей, преобразование версий, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 03-custom-resources level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 03-custom-resources level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [10 · Вебхуки и версии API (Kubernetes operators)](../10-webhooks/overview.ru.md)
