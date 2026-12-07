---
title: "Квиз: 04 · Взаимодействие компонентов"
lang: ru
track: angular
kind: module
doc: quiz
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 04 · Взаимодействие компонентов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем читают вход, объявленный через `input()`?

- A) `value.value`
- B) Вызовом `value()`
- C) Как поле `value`
- D) `value.get()`

<details><summary>Ответ</summary>

**B.** Это сигнал.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как дочерний компонент сообщает родителю?

- A) `viewChild`
- B) `ng-content`
- C) `output().emit()`
- D) Меняет вход

<details><summary>Ответ</summary>

**C.** Выход.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `<ng-content select="[title]">`?

- A) Ищет тег `title`
- B) Задаёт заголовок
- C) Скрывает атрибут
- D) Принимает элементы с атрибутом `title`

<details><summary>Ответ</summary>

**D.** CSS-подобный селектор.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `<app-x disabled />` и `input(false, {transform: booleanAttribute})` даст:

- A) `true`
- B) `false`
- C) `''`
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Присутствие атрибута.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `[(stars)]="value"` работает, если в дочернем:

- A) `stars = signal(0)`
- B) `stars = model(0)`
- C) `stars = input(0)`
- D) `stars = output()`

<details><summary>Ответ</summary>

**B.** `model` даёт пару.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Тип `viewChild('x')` без `required`:

- A) Массив
- B) Промис
- C) Сигнал, который может быть `undefined`
- D) Всегда элемент

<details><summary>Ответ</summary>

**C.** Элемента может не быть.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Панель с `@if` вокруг `ng-content` закрыта. Тяжёлый ребёнок:

- A) Не создаётся
- B) Создаётся при открытии
- C) Вызывает ошибку
- D) Всё равно создаётся

<details><summary>Ответ</summary>

**D.** Принадлежит родителю.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `(saved)` на `div`, обёртывающем дочерний компонент:

- A) Не сработает
- B) Сработает через всплытие
- C) Сработает дважды
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Выходы не всплывают.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Где читать `input.required` не рано?

- A) В декораторе
- B) В `ngOnInit`, `computed`, шаблоне
- C) В конструкторе
- D) В инициализаторе поля

<details><summary>Ответ</summary>

**B.** Значение ещё не задано.
→ [Экспертная теория](expert.ru.md)

</details>
