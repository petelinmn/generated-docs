---
title: "Квиз: 08 · Права и безопасность"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Права и безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Код вызывает `r.Get` через кэш менеджера. Какие глаголы нужны?

- A) `get`
- B) `get`, `list`
- C) `get`, `list`, `watch`
- D) `*`

<details>
<summary>Ответ</summary>


**C.** Кэш строится списком и наблюдением. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Оператор работает через `make run`, а в кластере падает с `forbidden`. Почему?

<details>
<summary>Ответ</summary>


На машине он использовал права разработчика, в кластере — права своей учётной записи. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где исправлять роль, созданную Kubebuilder?

<details>
<summary>Ответ</summary>


В маркере `+kubebuilder:rbac`, затем `make manifests`: файл роли перезаписывается. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему оператору магазина не выдан `delete` на Deployment?

<details>
<summary>Ответ</summary>


Deployment удаляет сборщик мусора по ссылке на владельца. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делает `kubectl auth can-i --as=…`?

<details>
<summary>Ответ</summary>


Спрашивает сервер, разрешено ли действие указанной учётной записи; само действие не выполняется. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Оператору выдали `Role` в одном пространстве имён, и он пишет `cannot list … at the cluster scope`. Что забыли?

<details>
<summary>Ответ</summary>


Ограничить кэш через `DefaultNamespaces`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Пользователь просит поле `serviceAccountName` в `spec` магазина. В чём риск?

<details>
<summary>Ответ</summary>


Любой, кто создаёт магазины, запустит контейнер от имени чужой учётной записи. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему сервер отклонил роль, которую создаёт оператор?

<details>
<summary>Ответ</summary>


Она содержит права, которых нет у самого оператора. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем грозит отсутствие права на `teashops/finalizers`?

<details>
<summary>Ответ</summary>


В кластерах с проверкой `OwnerReferencesPermissionEnforcement` не удастся создать объект с `blockOwnerDeletion: true`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Deployment создан с предупреждением Pod Security, а Pod нет. Почему?

<details>
<summary>Ответ</summary>


Режим `enforce` применяется к Pod: Deployment принят, а его Pod отклонены. → [Экспертная теория](expert.ru.md)


</details>
