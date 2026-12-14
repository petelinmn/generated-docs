---
title: "Квиз: маршрутизация"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: маршрутизация

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Как объявить страницу?

<details><summary>Ответ</summary>

Директивой `@page "/путь"`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что покажет `/products/abc` при маршруте `{Id:int}`?

<details><summary>Ответ</summary>

Страницу «не найдено»: маршрут не подходит. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где в макете появляется страница?

<details><summary>Ответ</summary>

Там, где стоит `@Body`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему корневая `NavLink` активна на всех страницах?

<details><summary>Ответ</summary>

Нет `Match="NavLinkMatch.All"`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что получит `Path` по адресу `/docs/a/b` при `{*Path}`?

<details><summary>Ответ</summary>

`a/b`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `replace: true`?

<details><summary>Ответ</summary>

Заменяет текущую запись истории. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что перехватывает `ConfirmExternalNavigation`?

<details><summary>Ответ</summary>

Уход из приложения: закрытие вкладки, внешняя ссылка. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что сделать, если запись по `Id` не найдена?

<details><summary>Ответ</summary>

`Navigation.NotFound()`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найди ошибку

```csharp
protected override void OnInitialized() => Navigation.LocationChanged += Changed;
```

<details><summary>Ответ</summary>

Нет отписки в `Dispose`: утечка и вызовы на удалённом компоненте. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: страницы из подключённой библиотеки открываются по клику, но при обновлении дают 404. Почему?

<details><summary>Ключевые пункты ответа</summary>

- Сборка указана у `Router`, но не в `AddAdditionalAssemblies` на сервере.
- Клик обрабатывает интерактивный маршрутизатор, обновление идёт на сервер.

</details>
