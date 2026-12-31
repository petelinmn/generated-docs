---
title: "Упражнения: 07 · Статус и события"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Статус и события

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Закрытый магазин

**Задача:** при `replicas: 0` условие `Ready` должно быть `False` с причиной `Closed`.

<details>
<summary>Подсказка</summary>


Добавьте ветку в `readyCondition` до проверки реплик.


</details>

<details>
<summary>Решение</summary>


```go
case *dep.Spec.Replicas == 0:
	c.Reason, c.Message = "Closed", "replicas is 0"
```

Ветка стоит после проверки `err != nil`: до неё `dep` может быть `nil`.


</details>

## 2. Отсутствующий Secret

**Задача:** магазину нужен `Secret` с паролем базы. Если его нет, оператор сообщает `SecretNotFound` и продолжает работу, когда `Secret` появится.

<details>
<summary>Подсказка</summary>


`apierrors.IsNotFound` и повтор с паузой либо наблюдение за `Secret`.


</details>

<details>
<summary>Решение</summary>


При `IsNotFound` записать условие `Ready=False`, `reason: SecretNotFound`, `message` с именем (но не содержимым) и вернуть `ctrl.Result{RequeueAfter: time.Minute}, nil`. Быстрее реагирует наблюдение: `Watches(&corev1.Secret{}, handler.EnqueueRequestsFromMapFunc(…))`, где функция находит магазины, ссылающиеся на этот `Secret`.


</details>

## 3. Бесконечный цикл

**Задача:** в сообщение условия добавили `time.Now()`, и оператор загрузил процессор. Почему и как исправить?

<details>
<summary>Решение</summary>


Сообщение каждый раз новое, статус отличается от сохранённого, запись порождает событие и новый проход. Убрать время из сообщения: момент перехода уже хранит `lastTransitionTime`.


</details>
