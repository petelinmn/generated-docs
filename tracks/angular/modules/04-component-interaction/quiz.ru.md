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
updated: 2026-12-08
---

# Квиз: 04 · Взаимодействие компонентов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как передать число 5 во вход `amount`?

- A) `{{amount=5}}`
- B) `[amount]="5"`
- C) `amount="5"`
- D) `(amount)="5"`

<details><summary>Ответ</summary>

**B.** Скобки дают выражение.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем читают вход, объявленный через `input()`?

- A) `value.get()`
- B) `value.value`
- C) Вызовом `value()`
- D) Как поле `value`

<details><summary>Ответ</summary>

**C.** Это сигнал.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как дочерний компонент сообщает родителю?

- A) Меняет вход
- B) `viewChild`
- C) `ng-content`
- D) `output().emit()`

<details><summary>Ответ</summary>

**D.** Выход.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `<ng-content select="[title]">`?

- A) Принимает элементы с атрибутом `title`
- B) Ищет тег `title`
- C) Задаёт заголовок
- D) Скрывает атрибут

<details><summary>Ответ</summary>

**A.** CSS-подобный селектор.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `<app-x disabled />` и `input(false, {transform: booleanAttribute})` даст:

- A) Ошибку
- B) `true`
- C) `false`
- D) `''`

<details><summary>Ответ</summary>

**B.** Присутствие атрибута.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `[(stars)]="value"` работает, если в дочернем:

- A) `stars = output()`
- B) `stars = signal(0)`
- C) `stars = model(0)`
- D) `stars = input(0)`

<details><summary>Ответ</summary>

**C.** `model` даёт пару.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Тип `viewChild('x')` без `required`:

- A) Всегда элемент
- B) Массив
- C) Промис
- D) Сигнал, который может быть `undefined`

<details><summary>Ответ</summary>

**D.** Элемента может не быть.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Панель с `@if` вокруг `ng-content` закрыта. Тяжёлый ребёнок:

- A) Всё равно создаётся
- B) Не создаётся
- C) Создаётся при открытии
- D) Вызывает ошибку

<details><summary>Ответ</summary>

**A.** Принадлежит родителю.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `(saved)` на `div`, обёртывающем дочерний компонент:

- A) Ошибка компиляции
- B) Не сработает
- C) Сработает через всплытие
- D) Сработает дважды

<details><summary>Ответ</summary>

**B.** Выходы не всплывают.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где читать `input.required` не рано?

- A) В инициализаторе поля
- B) В декораторе
- C) В `ngOnInit`, `computed`, шаблоне
- D) В конструкторе

<details><summary>Ответ</summary>

**C.** Значение ещё не задано.
→ [Экспертная теория](expert.ru.md)

</details>
