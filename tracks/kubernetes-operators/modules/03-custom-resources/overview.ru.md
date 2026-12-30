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
updated: 2026-12-30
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

{{crd.yaml:code}}

{{shop.yaml:code}}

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

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
