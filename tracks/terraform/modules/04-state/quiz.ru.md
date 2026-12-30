---
title: "Квиз: State"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: State

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что хранит state?

<details><summary>Ответ</summary>

Адреса, идентификаторы, атрибуты.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Скрывает ли `sensitive` значение в файле?

<details><summary>Ответ</summary>

Нет.

</details>

## 3. 🟢 Что предложит план без state?

<details><summary>Ответ</summary>

Создать всё заново.

</details>

## 4. 🟢 Что такое backend?

<details><summary>Ответ</summary>

Хранилище state.

</details>

## 5. 🟡 Что делает `state rm`?

<details><summary>Ответ</summary>

Забывает объект.

</details>

## 6. 🟡 Зачем версионировать хранилище?

<details><summary>Ответ</summary>

Восстановить state.

</details>

## 7. 🟡 Что сделать после смены backend?

<details><summary>Ответ</summary>

`init -migrate-state`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: state на сетевой папке без блокировки

<details><summary>Ответ</summary>

Два запуска испортят его.

</details>

## 9. 🔴 Что содержит сохранённый план?

<details><summary>Ответ</summary>

Значения, в том числе секреты.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 State удалён, ресурсы живы. План?

<details><summary>Ответ</summary>

Восстановить версию; иначе импорт.

</details>
