---
title: "Квиз: 14 · Стили и анимации"
lang: ru
track: angular
kind: module
doc: quiz
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 14 · Стили и анимации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `[class.active]="false"`:

- A) Элемент скроется
- B) Класса не будет
- C) Будет класс `false`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Привязка включает и выключает.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как стилизовать сам элемент компонента из его стилей?

- A) `:self`
- B) `::part`
- C) `:host`
- D) `:root`

<details><summary>Ответ</summary>

**C.** Селектор Angular и Shadow DOM.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `::ng-deep em { color: blue }`:

- A) Только на свои
- B) Только на дочерние
- C) Игнорируется
- D) Действует на все `em` страницы

<details><summary>Ответ</summary>

**D.** Атрибут не добавляется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `style="color: red" [style.color]="undefined"` даёт:

- A) Красный
- B) Без цвета
- C) Чёрный
- D) Ошибку

<details><summary>Ответ</summary>

**A.** `undefined` уступает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `[style]="{color:'green'}" [style.color]="'blue'"`:

- A) Зависит от порядка атрибутов
- B) blue
- C) green
- D) black

<details><summary>Ответ</summary>

**B.** Конкретная привязка сильнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чего не даёт `ShadowDom` по сравнению с `Emulated`?

- A) Изолирует свои стили
- B) Кладёт разметку внутрь корня
- C) Не меняет поведение событий и `slot`
- D) Создаёт shadow root

<details><summary>Ответ</summary>

**C.** Поведение как раз меняется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Обработчик `animate.leave` не вызвал `animationComplete`. Что будет?

- A) Останется навсегда
- B) Ошибка
- C) Удалится сразу
- D) Элемент удалится по таймауту

<details><summary>Ответ</summary>

**D.** `MAX_ANIMATION_TIMEOUT`.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 В тесте классы `animate.enter` не появляются. Первая причина:

- A) Анимации выключены в `TestBed`
- B) Нужен `@angular/animations`
- C) Нужен zone.js
- D) Нужен `ShadowDom`

<details><summary>Ответ</summary>

**A.** Задайте `animationsEnabled`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `@angular/animations` в Angular 22:

- A) Обязателен для CSS-переходов
- B) Устаревший пакет
- C) Единственный способ анимировать
- D) Часть ядра

<details><summary>Ответ</summary>

**B.** Замена — `animate.enter` и `animate.leave`.
→ [Экспертная теория](expert.ru.md)

</details>
