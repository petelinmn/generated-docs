---
title: "Квиз: Тесты и политики"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Тесты и политики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что проверяет `fmt -check`?

<details><summary>Ответ</summary>

Форматирование.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Обращается ли `validate` к облаку?

<details><summary>Ответ</summary>

Нет.

</details>

## 3. 🟢 Где писать тесты?

<details><summary>Ответ</summary>

`*.tftest.hcl`.

</details>

## 4. 🟢 Что такое `assert`?

<details><summary>Ответ</summary>

Утверждение прогона.

</details>

## 5. 🟡 Почему второй прогон прошёл?

<details><summary>Ответ</summary>

Ожидался отказ условия.

</details>

## 6. 🟡 Код возврата `fmt -check` при нарушении в примере?

<details><summary>Ответ</summary>

3.

</details>

## 7. 🟡 Зачем `precondition`?

<details><summary>Ответ</summary>

Остановить неверный план.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: сообщение «Invalid»

<details><summary>Ответ</summary>

Не объясняет, что исправить.

</details>

## 9. 🔴 Как запретить удаление баз во всех командах?

<details><summary>Ответ</summary>

Политика по JSON плана.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте проверки общего модуля

<details><summary>Ответ</summary>

fmt, validate, validation, тесты plan и apply в песочнице, сканер.

</details>
