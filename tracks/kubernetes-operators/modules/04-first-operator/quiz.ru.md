---
title: "Квиз: 04 · Первый оператор"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 04 · Первый оператор

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Из чего состоит оператор?

<details>
<summary>Ответ</summary>


CRD и контроллер. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что получает `Reconcile`?

- A) событие с изменениями
- B) имя объекта
- C) старый и новый объект
- D) манифест

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает `IgnoreNotFound`?

<details>
<summary>Ответ</summary>


Считает отсутствие объекта не ошибкой. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что будет после `kubectl scale` дочернего Deployment?

<details>
<summary>Ответ</summary>


Контроллер вернёт число реплик из `TeaShop`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Откуда берётся значение по умолчанию `replicas`?

<details>
<summary>Ответ</summary>


Из маркера `+kubebuilder:default` в схеме CRD. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Откуда читает клиент менеджера?

<details>
<summary>Ответ</summary>


Из кэша. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что происходит после ошибки `Reconcile`?

<details>
<summary>Ответ</summary>


Ключ возвращается в очередь с паузой. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Почему `Selector` заполняют только при создании?

<details>
<summary>Ответ</summary>


Он неизменяем. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 С какими правами работает `make run`?

<details>
<summary>Ответ</summary>


С правами вашего kubeconfig. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `Replicas` — указатель?

<details>
<summary>Ответ</summary>


Чтобы отличать «не задано» от нуля. → [Экспертная теория](expert.ru.md)


</details>
