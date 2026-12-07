---
title: "Квиз: 09 · Формы"
lang: ru
track: angular
kind: module
doc: quiz
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 09 · Формы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что нужно для `formControlName`?

- A) Ничего
- B) `ReactiveFormsModule` и `[formGroup]`
- C) `FormsModule`
- D) `FormField`

<details><summary>Ответ</summary>

**B.** Директивы реактивных форм.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Отключённое поле в `form.value`:

- A) Равно `null`
- B) Вызывает ошибку
- C) Отсутствует
- D) Присутствует

<details><summary>Ответ</summary>

**C.** Есть в `getRawValue`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Асинхронная проверка выполняется. `valid()` и `invalid()`:

- A) `true` и `false`
- B) `false` и `true`
- C) Оба `true`
- D) Оба `false`

<details><summary>Ответ</summary>

**D.** Состояние ожидания.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `reset()` у `new FormControl('a')` даст:

- A) `null`
- B) `'a'`
- C) `''`
- D) `undefined`

<details><summary>Ответ</summary>

**A.** Без `nonNullable`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Скрытое через `hidden` обязательное поле:

- A) Получает значение по умолчанию
- B) Не делает форму невалидной
- C) Блокирует отправку
- D) Удаляется из модели

<details><summary>Ответ</summary>

**B.** Не проверяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `submit` при невалидной форме:

- A) Бросает исключение
- B) Очищает форму
- C) Не вызывает действие
- D) Вызывает действие

<details><summary>Ответ</summary>

**C.** Возвращает `false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `patchValue` с лишним ключом:

- A) Бросит ошибку
- B) Добавит поле
- C) Сбросит форму
- D) Молча пропустит

<details><summary>Ответ</summary>

**D.** Частичное обновление.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `required` в Signal Forms для значения `0`:

- A) Считает заполненным
- B) Считает пустым
- C) Бросает ошибку
- D) Зависит от типа поля

<details><summary>Ответ</summary>

**A.** Ноль — значение.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Достаточно ли проверки в форме?

- A) Да с `validateHttp`
- B) Нет, сервер проверяет сам
- C) Да
- D) Да, если типизирована

<details><summary>Ответ</summary>

**B.** Клиент можно обойти.
→ [Экспертная теория](expert.ru.md)

</details>
