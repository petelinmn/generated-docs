---
title: "Квиз: 05 · Формы и админка"
lang: ru
track: django
kind: module
doc: quiz
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 05 · Формы и админка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Откуда брать проверенные данные?

- A) `request.POST`
- B) `form.data`
- C) `form.cleaned_data`
- D) `form.initial`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что отличает `ModelForm`?

<details>
<summary>Ответ</summary>


Поля и часть проверок берутся из модели, есть `save()`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `POST` без CSRF-токена:

- A) 200
- B) 403
- C) 404
- D) 302

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делать после успешного сохранения?

<details>
<summary>Ответ</summary>


Перенаправить. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Где проверить правило, связывающее два поля?

<details>
<summary>Ответ</summary>


В `clean`. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что должен вернуть `clean_<field>`?

<details>
<summary>Ответ</summary>


Значение поля: оно заменит прежнее. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Вызывает ли действие с `update()` метод `save()`?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Без `validate_max` значение `max_num`:

<details>
<summary>Ответ</summary>


Ограничивает показ форм, но не является правилом проверки по числу (кроме жёсткого защитного предела). → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `initial` и пустое отправленное поле:

<details>
<summary>Ответ</summary>


`initial` не подставляется. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Вызывает ли `save()` модели `full_clean`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
