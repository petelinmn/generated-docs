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
updated: 2026-12-08
---

# Квиз: 09 · Формы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Пользователь ввёл текст в `[formField]`. Что изменилось?

- A) Ничего до отправки
- B) Сигнал модели
- C) Только DOM
- D) `FormControl`

<details><summary>Ответ</summary>

**B.** Двусторонняя связь.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что нужно для `formControlName`?

- A) `FormField`
- B) Ничего
- C) `ReactiveFormsModule` и `[formGroup]`
- D) `FormsModule`

<details><summary>Ответ</summary>

**C.** Директивы реактивных форм.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Отключённое поле в `form.value`:

- A) Присутствует
- B) Равно `null`
- C) Вызывает ошибку
- D) Отсутствует

<details><summary>Ответ</summary>

**D.** Есть в `getRawValue`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Асинхронная проверка выполняется. `valid()` и `invalid()`:

- A) Оба `false`
- B) `true` и `false`
- C) `false` и `true`
- D) Оба `true`

<details><summary>Ответ</summary>

**A.** Состояние ожидания.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `reset()` у `new FormControl('a')` даст:

- A) `undefined`
- B) `null`
- C) `'a'`
- D) `''`

<details><summary>Ответ</summary>

**B.** Без `nonNullable`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Скрытое через `hidden` обязательное поле:

- A) Удаляется из модели
- B) Получает значение по умолчанию
- C) Не делает форму невалидной
- D) Блокирует отправку

<details><summary>Ответ</summary>

**C.** Не проверяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `submit` при невалидной форме:

- A) Вызывает действие
- B) Бросает исключение
- C) Очищает форму
- D) Не вызывает действие

<details><summary>Ответ</summary>

**D.** Возвращает `false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `patchValue` с лишним ключом:

- A) Молча пропустит
- B) Бросит ошибку
- C) Добавит поле
- D) Сбросит форму

<details><summary>Ответ</summary>

**A.** Частичное обновление.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `required` в Signal Forms для значения `0`:

- A) Зависит от типа поля
- B) Считает заполненным
- C) Считает пустым
- D) Бросает ошибку

<details><summary>Ответ</summary>

**B.** Ноль — значение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Достаточно ли проверки в форме?

- A) Да, если типизирована
- B) Да с `validateHttp`
- C) Нет, сервер проверяет сам
- D) Да

<details><summary>Ответ</summary>

**C.** Клиент можно обойти.
→ [Экспертная теория](expert.ru.md)

</details>
