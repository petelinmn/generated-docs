---
title: "Квиз: 07 · Маршрутизация"
lang: ru
track: angular
kind: module
doc: quiz
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 07 · Маршрутизация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где показывается компонент маршрута?

- A) `<ng-template>`
- B) `<router-outlet>`
- C) `<ng-content>`
- D) Прямо в `<body>`

<details><summary>Ответ</summary>

**B.** Точка вывода.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тип параметра `:id` во входе:

- A) Как объявлен `input<number>`
- B) Объект
- C) Строка
- D) Число

<details><summary>Ответ</summary>

**C.** URL — текст; преобразуйте `numberAttribute`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Ссылка внутри приложения без перезагрузки:

- A) `href`
- B) `window.location`
- C) `src`
- D) `routerLink`

<details><summary>Ответ</summary>

**D.** Перехватывается маршрутизатором.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `canMatch` вернул `false`, есть второй маршрут с тем же путём:

- A) Откроется второй
- B) Переход отменится
- C) Ошибка
- D) Откроется первый

<details><summary>Ответ</summary>

**A.** Маршрут пропущен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Защищает ли `canActivate` данные?

- A) Только с lazy
- B) Нет, это только интерфейс
- C) Да
- D) Только в production

<details><summary>Ответ</summary>

**B.** Клиент можно изменить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Resolver бросил ошибку без обработки:

- A) Повторится
- B) Откроется `**`
- C) Переход не состоится
- D) Компонент получит `undefined`

<details><summary>Ответ</summary>

**C.** `NavigationError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Переход `/users/1` → `/users/2`: компонент:

- A) Создаётся заново
- B) Дублируется
- C) Уничтожается
- D) Переиспользуется

<details><summary>Ответ</summary>

**D.** Тот же маршрут.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что делает `loadChildren`?

- A) Лениво загружает набор маршрутов
- B) Загружает данные
- C) Создаёт дочерние компоненты
- D) Проверяет права

<details><summary>Ответ</summary>

**A.** Отдельный чанк.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `providers` на маршруте видны:

- A) Только guard
- B) Этому маршруту и дочерним
- C) Всему приложению
- D) Соседним маршрутам

<details><summary>Ответ</summary>

**B.** Свой инжектор окружения.
→ [Экспертная теория](expert.ru.md)

</details>
