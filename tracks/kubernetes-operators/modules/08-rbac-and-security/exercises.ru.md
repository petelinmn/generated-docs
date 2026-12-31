---
title: "Упражнения: 08 · Права и безопасность"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 08 · Права и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Новый дочерний объект

**Задача:** оператор стал создавать `Service` для магазина и следит за ним через `Owns`. Какой маркер добавить?

<details>
<summary>Подсказка</summary>


`Service` — в основной группе API.


</details>

<details>
<summary>Решение</summary>


```go
// +kubebuilder:rbac:groups="",resources=services,verbs=get;list;watch;create;update;patch
```

`get;list;watch` нужны кэшу, `create;update` — функции `CreateOrUpdate`.


</details>

## 2. Один секрет

**Задача:** оператор читает пароль базы из `Secret` `shop-db` в пространстве `teashop-system`. Опишите минимальные права и способ чтения.

<details>
<summary>Подсказка</summary>


Кэш потребует `list` и `watch`.


</details>

<details>
<summary>Решение</summary>


```go
// +kubebuilder:rbac:groups="",namespace=teashop-system,resources=secrets,resourceNames=shop-db,verbs=get
```

Читать через `mgr.GetAPIReader()`: он обращается к серверу напрямую, и `get` достаточно.


</details>

## 3. Разбор роли

**Задача:** найдите в роли лишнее.

```yaml
rules:
  - apiGroups: ["*"]
    resources: ["*"]
    verbs: ["get", "list", "watch"]
  - apiGroups: [""]
    resources: ["pods"]
    verbs: ["create"]
```

<details>
<summary>Решение</summary>


Первое правило читает всё, включая `Secret` всех пространств имён. Второе позволяет запустить Pod от имени любой учётной записи — вместе это почти права администратора. Заменить первое перечнем нужных ресурсов, а Pod создавать через Deployment в одном пространстве имён, выбирая учётную запись в коде.


</details>
