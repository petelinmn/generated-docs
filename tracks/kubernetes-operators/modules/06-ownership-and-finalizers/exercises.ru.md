---
title: "Упражнения: 06 · Владение и финализаторы"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 06 · Владение и финализаторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Объект в другом пространстве имён

**Задача:** оператор создаёт ConfigMap в пространстве `monitoring`. Как убрать его при удалении магазина?

<details>
<summary>Решение</summary>


Ссылка на владельца невозможна. Добавить финализатор и удалять объект явно: `client.IgnoreNotFound(c.Delete(ctx, cm))`, затем снять финализатор. Связать объекты метками с пространством имён и именем владельца.


</details>

## 2. Очистка с ожиданием

**Задача:** внешняя система удаляет ресурс асинхронно.

<details>
<summary>Подсказка</summary>


Не ждите внутри прохода.


</details>

<details>
<summary>Решение</summary>


Запросить удаление и вернуть `ctrl.Result{RequeueAfter: 10 * time.Second}`, пока ресурс существует; финализатор снять, когда проверка покажет, что его нет.


</details>

## 3. Диагностика

**Задача:** `kubectl delete teashop main` не завершается. Что проверить?

<details>
<summary>Решение</summary>


`kubectl get teashop main -o yaml`: `deletionTimestamp` и `finalizers`; работает ли оператор; его журнал. Снимать финализатор вручную — последнее средство, с ручной очисткой внешних ресурсов.


</details>
