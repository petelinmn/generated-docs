---
title: "Квиз: 01 · API и цикл согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · API и цикл согласования

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где описано желаемое состояние?

- A) `status`
- B) `spec`
- C) `metadata`
- D) в контроллере

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Deployment создан на сервере без контроллеров. Что будет с подами?

<details>
<summary>Ответ</summary>


Их не будет: объект только сохранён. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Идемпотентное согласование — это:

- A) выполняется один раз
- B) повторный запуск при том же состоянии ничего не меняет
- C) не читает состояние
- D) работает только по событиям

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему уровневая модель надёжнее событийной?

<details>
<summary>Ответ</summary>


Пропущенное событие не теряет информацию: сравнивается состояние. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Что увеличивает `generation`?

- A) новая метка
- B) изменение `spec`
- C) чтение
- D) изменение `status`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 `replace` со старой `resourceVersion`:

<details>
<summary>Ответ</summary>


Конфликт. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Объект с финализатором после `delete`:

<details>
<summary>Ответ</summary>


Остаётся с `deletionTimestamp`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Что делает `--dry-run=server`?

<details>
<summary>Ответ</summary>


Проходит проверки и admission без записи в etcd. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Ответ `410 Gone` на watch:

<details>
<summary>Ответ</summary>


Версия устарела; нужно заново выполнить list. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Одно имя, объект пересоздан. Что отличается наверняка?

<details>
<summary>Ответ</summary>


`uid`. → [Экспертная теория](expert.ru.md)


</details>
