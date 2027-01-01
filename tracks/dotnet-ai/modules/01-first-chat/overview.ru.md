---
title: "01 · Первый чат"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 01-first-chat
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · Первый чат

🌐 **Русский** · [English](overview.en.md)

> `IChatClient` — общий интерфейс к языковым моделям: список сообщений на входе, ответ на выходе. Поставщика меняют одной строкой.

## Коротко

Модуль о первом разговоре с моделью из C#: как послать сообщение, как модель «помнит» диалог, как показывать ответ по мере появления.

## Ключевые идеи

- Код приложения зависит от `IChatClient`, а не от библиотеки поставщика.
- У сообщения есть роль: системная, пользователь, помощник, инструмент.
- Модель ничего не помнит: вся история передаётся в каждом запросе.
- Стриминг отдаёт ответ кусочками и показывает текст сразу.
- Подставной клиент позволяет писать и проверять код без сети и ключа.

## Минимальный пример

Нужен файл `FakeChatClient.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"I have received: {messages[^1].Text}"));

ChatResponse response = await client.GetResponseAsync("Where is my order 1042?");
Console.WriteLine(response.Text);
```

```text
I have received: Where is my order 1042?
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| ответы на вопросы, тексты, разбор писем | модель через `IChatClient` |
| точные правила, деньги, статусы | обычный код |
| нужна редкая возможность одного поставщика | его библиотека напрямую |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `IChatClient`, сообщения и роли, история, стриминг |
| [2. Продвинутая теория](advanced.ru.md) | настройки запроса, ответ изнутри, картинки, сокращение истории, ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, свой клиент, `GetService`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 01-first-chat level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 01-first-chat level 6` |

## Связанные материалы

- [API языковых моделей](../../../llm/modules/03-llm-apis/overview.ru.md)
- [Как работают LLM](../../../llm/modules/01-how-llms-work/overview.ru.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.ru.md)
