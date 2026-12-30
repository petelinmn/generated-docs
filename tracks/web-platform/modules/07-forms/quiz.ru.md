---
title: "Квиз: Формы"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Формы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какое поле не попадёт в отправку?

- A) пустое с `name`
- B) без `name`
- C) `readonly`
- D) `hidden`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что передаст отмеченный чекбокс без `value`?

<details><summary>Ответ</summary>

`on`.

</details>

## 3. 🟢 Где данные при `method="get"`?

<details><summary>Ответ</summary>

В строке запроса адреса.

</details>

## 4. 🟢 Найдите ошибку: `<form method="post"><input type="file" name="f"></form>`

<details><summary>Ответ</summary>

Нет `enctype="multipart/form-data"`: уйдёт только имя файла.

</details>

## 5. 🟡 Пройдёт ли проверку пустое поле с `pattern="\d{5}"` без `required`?

<details><summary>Ответ</summary>

Да.

</details>

## 6. 🟡 Возникнет ли `submit`, если обязательное поле пусто?

<details><summary>Ответ</summary>

Нет, возникнет `invalid`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верное

- [ ] A) `form.submit()` проверяет поля.
- [ ] B) `requestSubmit()` вызывает событие.
- [ ] C) `value` числового поля — строка.
- [ ] D) `disabled` поле отправляется.

<details><summary>Ответ</summary>

**B, C.**

</details>

## 8. 🟡 Как добавить в `FormData` нажатую кнопку?

<details><summary>Ответ</summary>

`new FormData(form, event.submitter)`.

</details>

## 9. 🔴 Какая кнопка сработает по Enter в поле?

<details><summary>Ответ</summary>

Первая кнопка отправки в порядке документа.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему проверки в браузере недостаточно?

<details><summary>Ключевые пункты ответа</summary>

- запрос можно отправить без страницы;
- атрибуты и скрипт меняются пользователем;
- правила должен проверять сервер.

</details>
