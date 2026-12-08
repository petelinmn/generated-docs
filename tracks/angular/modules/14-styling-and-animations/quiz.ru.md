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

## 1. 🟢 Стиль `p { color: red }` в компоненте покрасит:

- A) Ничего
- B) Только `p` его шаблона
- C) Все `p` на странице
- D) `p` его и дочерних компонентов

<details><summary>Ответ</summary>

**B.** `Emulated` по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `[class.active]="false"`:

- A) Ошибка
- B) Элемент скроется
- C) Класса не будет
- D) Будет класс `false`

<details><summary>Ответ</summary>

**C.** Привязка включает и выключает.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как стилизовать сам элемент компонента из его стилей?

- A) `:root`
- B) `:self`
- C) `::part`
- D) `:host`

<details><summary>Ответ</summary>

**D.** Селектор Angular и Shadow DOM.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `::ng-deep em { color: blue }`:

- A) Действует на все `em` страницы
- B) Только на свои
- C) Только на дочерние
- D) Игнорируется

<details><summary>Ответ</summary>

**A.** Атрибут не добавляется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `style="color: red" [style.color]="undefined"` даёт:

- A) Ошибку
- B) Красный
- C) Без цвета
- D) Чёрный

<details><summary>Ответ</summary>

**B.** `undefined` уступает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `[style]="{color:'green'}" [style.color]="'blue'"`:

- A) black
- B) Зависит от порядка атрибутов
- C) blue
- D) green

<details><summary>Ответ</summary>

**C.** Конкретная привязка сильнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чего не даёт `ShadowDom` по сравнению с `Emulated`?

- A) Создаёт shadow root
- B) Изолирует свои стили
- C) Кладёт разметку внутрь корня
- D) Не меняет поведение событий и `slot`

<details><summary>Ответ</summary>

**D.** Поведение как раз меняется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Обработчик `animate.leave` не вызвал `animationComplete`. Что будет?

- A) Элемент удалится по таймауту
- B) Останется навсегда
- C) Ошибка
- D) Удалится сразу

<details><summary>Ответ</summary>

**A.** `MAX_ANIMATION_TIMEOUT`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 В тесте классы `animate.enter` не появляются. Первая причина:

- A) Нужен `ShadowDom`
- B) Анимации выключены в `TestBed`
- C) Нужен `@angular/animations`
- D) Нужен zone.js

<details><summary>Ответ</summary>

**B.** Задайте `animationsEnabled`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `@angular/animations` в Angular 22:

- A) Часть ядра
- B) Обязателен для CSS-переходов
- C) Устаревший пакет
- D) Единственный способ анимировать

<details><summary>Ответ</summary>

**C.** Замена — `animate.enter` и `animate.leave`.
→ [Экспертная теория](expert.ru.md)

</details>
