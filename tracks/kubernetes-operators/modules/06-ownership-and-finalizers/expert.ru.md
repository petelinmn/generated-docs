---
title: "06 · Владение и финализаторы: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 06 · Владение и финализаторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Правила ссылок

| Правило | Следствие |
|---|---|
| namespaced-владелец — только того же пространства имён | между пространствами имён нужен финализатор |
| владельцем объекта без пространства имён не может быть namespaced-объект | то же |
| контроллер-владелец один | остальные — обычные владельцы (`SetOwnerReference`) |
| объект с несколькими владельцами живёт, пока жив хотя бы один | — |

## Подвохи

- `Owns` реагирует на объекты с владельцем-контроллером; обычная ссылка `SetOwnerReference` по умолчанию проход не запускает.
- Удаление пространства имён зависнет, если финализаторы внутри некому снять.
- Обработать удаление по событию без финализатора нельзя: событие можно пропустить, а объекта уже нет.
- `deletionTimestamp` установить или снять самому нельзя: его ставит сервер.
- `kubectl delete` по умолчанию ждёт исчезновения объекта и кажется зависшим.

## Вопросы с собеседований

<details>
<summary>Что такое ownerReference?</summary>


Запись о владельце в метаданных дочернего объекта.


</details>

<details>
<summary>Зачем в ней `uid`?</summary>


Чтобы отличать объект от нового с тем же именем.


</details>

<details>
<summary>Что делает финализатор?</summary>


Задерживает удаление до явного снятия.


</details>

<details>
<summary>Что такое `deletionTimestamp`?</summary>


Признак запрошенного удаления.


</details>

<details>
<summary>Когда нужен финализатор?</summary>


Когда есть что убирать вне возможностей сборщика мусора.


</details>

<details>
<summary>Почему объект «не удаляется»?</summary>


Остался финализатор.


</details>

<details>
<summary>Что будет при `--cascade=orphan`?</summary>


Дочерние объекты останутся.


</details>

<details>
<summary>Можно ли владельца из другого пространства имён?</summary>


Нет.


</details>

<details>
<summary>Чем `SetControllerReference` отличается от `SetOwnerReference`?</summary>


Первый отмечает управляющего владельца, такой один.


</details>

<details>
<summary>Как безопасно удалить оператор?</summary>


Сначала удалить его ресурсы и дождаться очистки, потом оператор и CRD.


</details>

## Чек-лист code review

- Финализатор добавляется до создания внешнего ресурса.
- Очистка идемпотентна и возвращает ошибку при сбое.
- Дочерним объектам назначен владелец.
- Нет ссылок между пространствами имён.
- Описан порядок удаления оператора.

## Связанные материалы

- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Первый оператор](../04-first-operator/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Owners and dependents](https://kubernetes.io/docs/concepts/overview/working-with-objects/owners-dependents/)
- [controllerutil](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/controller/controllerutil)
- [Finalizers](https://kubernetes.io/docs/concepts/overview/working-with-objects/finalizers/)
