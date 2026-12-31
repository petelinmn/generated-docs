---
title: "Квиз: 06 · Владение и финализаторы"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · Владение и финализаторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто удаляет объекты с владельцем?

<details>
<summary>Ответ</summary>


Сборщик мусора кластера. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что происходит при удалении объекта с финализатором?

- A) удаляется сразу
- B) ставится `deletionTimestamp`
- C) запрос отклоняется
- D) удаляется финализатор

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда добавлять финализатор?

<details>
<summary>Ответ</summary>


До создания внешнего ресурса. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сколько владельцев-контроллеров может быть?

<details>
<summary>Ответ</summary>


Один. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делать, если внешняя запись уже удалена?

<details>
<summary>Ответ</summary>


Считать очистку успешной. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает `--cascade=orphan`?

<details>
<summary>Ответ</summary>


Оставляет дочерние объекты. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Можно ли добавить финализатор удаляемому объекту?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Владелец в другом пространстве имён?

<details>
<summary>Ответ</summary>


Недопустим. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Запускает ли проход объект с обычной (не controller) ссылкой при `Owns`?

<details>
<summary>Ответ</summary>


По умолчанию нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему удаление пространства имён может зависнуть?

<details>
<summary>Ответ</summary>


Финализаторы внутри некому снять. → [Экспертная теория](expert.ru.md)


</details>
