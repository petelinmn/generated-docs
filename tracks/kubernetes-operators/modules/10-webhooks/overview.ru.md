---
title: "10 · Вебхуки и версии API"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 10-webhooks
part: 3
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Вебхуки и версии API

🌐 **Русский** · [English](overview.en.md)

> Вебхук — это адрес, который API-сервер спрашивает перед сохранением объекта: дополнить, принять или отклонить. Через такой же адрес сервер переводит объекты между версиями API.

## Коротко

Модуль разбирает вебхуки допуска, политику проверки без своего сервера и преобразование версий CRD.

## Ключевые идеи

- Изменяющий вебхук выполняется раньше проверяющего.
- Вебхук нужен, когда правилу не хватает самого объекта; остальное выразит схема или CEL.
- Недоступный вебхук с `failurePolicy: Fail` блокирует запись.
- `ValidatingAdmissionPolicy` проверяет правило внутри API-сервера.
- Объект хранится в одной версии, остальные получаются преобразованием без потерь.

## Минимальный пример

Политика `policy.yaml` запрещает тег `latest`:

```yaml
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicy
metadata:
  name: teashop-image
spec:
  failurePolicy: Fail
  matchConstraints:
    resourceRules:
      - apiGroups: ["shop.example.com"]
        apiVersions: ["v1"]
        operations: ["CREATE", "UPDATE"]
        resources: ["teashops"]
  validations:
    - expression: "!object.spec.image.endsWith(':latest')"
      messageExpression: "'use an exact version instead of ' + object.spec.image"
---
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicyBinding
metadata:
  name: teashop-image
spec:
  policyName: teashop-image
  validationActions: ["Deny"]
```

Магазин `shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: fresh
spec:
  image: tea-shop:latest
```

```bash
kubectl apply -f policy.yaml
sleep 5   # the server picks up a new policy within seconds
kubectl apply -f shop.yaml || true
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io/teashop-image created
validatingadmissionpolicybinding.admissionregistration.k8s.io/teashop-image created
The teashops "fresh" is invalid: : ValidatingAdmissionPolicy 'teashop-image' with binding 'teashop-image' denied request: use an exact version instead of tea-shop:latest
```

## Когда использовать и когда нет

| Правило | Средство |
|---|---|
| диапазон, шаблон, обязательное поле | схема CRD |
| связь полей одного объекта | CEL в CRD |
| правило для чужих типов | `ValidatingAdmissionPolicy` |
| нужны другие объекты или вычисление | вебхук |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | дополнение и проверка объектов, политика CEL, новая версия |
| [2. Продвинутая теория](advanced.ru.md) | доступность, потери при преобразовании, смена версии |
| [3. Экспертная теория](expert.ru.md) | путь запроса, параметры, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 10-webhooks level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 10-webhooks level 6` |

## Связанные материалы

- [Свои ресурсы (CRD)](../03-custom-resources/overview.ru.md)
- [Тестирование операторов](../09-testing/overview.ru.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)
- [12 · Поставка и обновление (Kubernetes operators)](../12-delivery/overview.ru.md)
