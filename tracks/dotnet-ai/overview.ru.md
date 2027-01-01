---
title: "AI на .NET"
lang: ru
track: dotnet-ai
kind: track
doc: overview
slug: dotnet-ai
tags: [csharp, dotnet, llm, agents, mcp, rag]
versions: ".NET 11, Microsoft.Extensions.AI, MCP C# SDK"
default_level: 4
status: draft
updated: 2026-12-31
---

# AI на .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о приложениях с языковыми моделями на [C#](../csharp/overview.ru.md): общие абстракции Microsoft.Extensions.AI, вызов инструментов, поиск по своим данным, агенты и MCP-серверы. Устройство самих моделей разобрано в треке [LLM](../llm/overview.ru.md).

**Пререквизиты:** C#: модули 01–13; LLM: вводные модули.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — помощник службы поддержки интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 11 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Модель | тесты и базовые примеры работают без сети и ключей на подставном `IChatClient`; реальная модель — по желанию |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Первый чат](modules/01-first-chat/overview.ru.md) — `IChatClient`, сообщения, роли, стриминг
- [02 · Промпты и структурированный ответ](modules/02-prompts-and-structured-output/overview.ru.md) — системный промпт, шаблоны, ответ в тип C#
- [03 · Вызов инструментов](modules/03-tool-calling/overview.ru.md) — `AIFunction`, описания параметров, цикл вызова, подтверждения
- [04 · Конвейер и внедрение зависимостей](modules/04-pipeline-and-di/overview.ru.md) — middleware чата, кэш, логирование, повторы

### Часть 2. Продвинутые темы

- [05 · Эмбеддинги и векторный поиск](modules/05-embeddings-and-vector-search/overview.ru.md) — `IEmbeddingGenerator`, хранилища векторов, близость
- [06 · Ответы по своим данным (RAG)](modules/06-rag/overview.ru.md) — разбиение документов, поиск, ссылки на источники
- [07 · MCP-серверы и клиенты](modules/07-mcp/overview.ru.md) — инструменты и ресурсы, транспорты, авторизация
- [08 · Агенты](modules/08-agents/overview.ru.md) — Microsoft Agent Framework, сессии, память
- [09 · Сценарии из нескольких агентов](modules/09-workflows/overview.ru.md) — графы шагов, участие человека, восстановление

### Часть 3. Темы для опытных

- [10 · Оценка качества и тесты](modules/10-evaluation-and-testing/overview.ru.md) — подставной клиент, наборы примеров, метрики
- [11 · Безопасность](modules/11-safety/overview.ru.md) — инъекции в промпт, права инструментов, персональные данные
- [12 · Эксплуатация](modules/12-production/overview.ru.md) — стоимость и токены, лимиты, трассировка, локальные модели

## Связанные треки

- [C#](../csharp/overview.ru.md)
- [LLM](../llm/overview.ru.md)
- [Claude](../claude/overview.ru.md)
- [ASP.NET Core](../aspnet-core/overview.ru.md)

## Источники

- [AI for .NET developers](https://learn.microsoft.com/dotnet/ai/)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
