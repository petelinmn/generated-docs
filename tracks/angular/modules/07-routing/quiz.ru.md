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
updated: 2026-12-08
---

# Квиз: 07 · Маршрутизация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Маршруты `:id`, затем `new`. Адрес `/products/new` покажет:

- A) Обе
- B) Страницу по `:id`
- C) Страницу `new`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Первое совпадение.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где показывается компонент маршрута?

- A) Прямо в `<body>`
- B) `<ng-template>`
- C) `<router-outlet>`
- D) `<ng-content>`

<details><summary>Ответ</summary>

**C.** Точка вывода.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Тип параметра `:id` во входе:

- A) Число
- B) Как объявлен `input<number>`
- C) Объект
- D) Строка

<details><summary>Ответ</summary>

**D.** URL — текст; преобразуйте `numberAttribute`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Ссылка внутри приложения без перезагрузки:

- A) `routerLink`
- B) `href`
- C) `window.location`
- D) `src`

<details><summary>Ответ</summary>

**A.** Перехватывается маршрутизатором.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `canMatch` вернул `false`, есть второй маршрут с тем же путём:

- A) Откроется первый
- B) Откроется второй
- C) Переход отменится
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Маршрут пропущен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Защищает ли `canActivate` данные?

- A) Только в production
- B) Только с lazy
- C) Нет, это только интерфейс
- D) Да

<details><summary>Ответ</summary>

**C.** Клиент можно изменить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Resolver бросил ошибку без обработки:

- A) Компонент получит `undefined`
- B) Повторится
- C) Откроется `**`
- D) Переход не состоится

<details><summary>Ответ</summary>

**D.** `NavigationError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Переход `/users/1` → `/users/2`: компонент:

- A) Переиспользуется
- B) Создаётся заново
- C) Дублируется
- D) Уничтожается

<details><summary>Ответ</summary>

**A.** Тот же маршрут.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что делает `loadChildren`?

- A) Проверяет права
- B) Лениво загружает набор маршрутов
- C) Загружает данные
- D) Создаёт дочерние компоненты

<details><summary>Ответ</summary>

**B.** Отдельный чанк.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `providers` на маршруте видны:

- A) Соседним маршрутам
- B) Только guard
- C) Этому маршруту и дочерним
- D) Всему приложению

<details><summary>Ответ</summary>

**C.** Свой инжектор окружения.
→ [Экспертная теория](expert.ru.md)

</details>
