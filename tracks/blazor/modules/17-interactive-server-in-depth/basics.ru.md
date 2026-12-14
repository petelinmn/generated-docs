---
title: "Blazor: Interactive Server — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [режимы рендеринга](../08-render-modes/basics.ru.md), [состояние](../09-dependency-injection-and-state/basics.ru.md).

## Зачем это нужно

Всё состояние такого приложения живёт на сервере. Если этого не учитывать, пользователь теряет введённое при сбое сети, а сервер — память из-за забытых вкладок.

## Что такое circuit

Circuit — это сеанс одной вкладки: дерево компонентов, scoped-сервисы и соединение SignalR (обычно WebSocket). Браузер присылает события, сервер отправляет обратно изменения разметки.

| Событие | Что происходит |
|---|---|
| открыта интерактивная страница | создан circuit |
| обрыв сети | circuit ждёт переподключения |
| связь вернулась вовремя | работа продолжается с тем же состоянием |
| срок вышел | circuit удалён |
| обновление страницы или закрытие вкладки | текущий circuit больше не нужен |

## Переподключение

Клиент переподключается сам. Шаблон проекта показывает окно состояния (`ReconnectModal`), которое можно изменить под приложение.

## Сохранение выбранного состояния

Свойство с `[PersistentState]` переживает паузу и вытеснение circuit, обычное поле — нет:

**Код:** [`Ex01_Cart.razor`](code/Examples/Ex01_Cart.razor)

```razor
<button id="add" @onclick="() => Count++">add</button>
<p id="persisted">persisted: @Count</p>
<p id="plain">plain field: @plain</p>
<button id="other" @onclick="() => plain++">add to the field</button>

@code {
    [PersistentState]
    public int Count { get; set; }

    private int plain;
}
```

В браузере: два нажатия «add» и одно «add to the field», затем пауза и возобновление. `persisted` остаётся 2, `plain field` снова 0.

## Ошибки новичка

- Считать, что поле компонента переживёт всё что угодно.
- Хранить в scoped-сервисе то, что должно пережить перезагрузку страницы.
- Думать, что у пользователя один circuit.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Ошибки и circuit](../13-error-handling-and-logging/basics.ru.md)

## Источники

- [SignalR guidance](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-11.0)
- [Server-side state management](https://learn.microsoft.com/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0)
