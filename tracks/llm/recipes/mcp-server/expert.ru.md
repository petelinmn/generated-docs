---
title: "Свой MCP-сервер: экспертная теория"
lang: ru
track: llm
kind: recipe
doc: expert
slug: mcp-server
part: 2
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Свой MCP-сервер: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что видит модель

```python
import asyncio
import json
import os

os.environ["NOTES_DB"] = ":memory:"
from mcp import Client
from notes import mcp


async def main():
    async with Client(mcp) as client:
        tool = next(t for t in (await client.list_tools()).tools if t.name == "search_notes")
        print(tool.description)
        print(json.dumps(tool.input_schema["properties"]["limit"]))
        print(tool.input_schema["required"])
        print([t.uri_template for t in (await client.list_resource_templates()).resource_templates])


asyncio.run(main())
```

```text
Find notes whose title or body contains the query. Returns ids and titles.
{"default": 5, "title": "Limit", "type": "integer"}
['query']
['note://{note_id}']
```

Описание и схема — единственное, по чему модель решает, что вызвать. Пишите, что инструмент возвращает и когда его применять.

## Проектирование поверхности

| Решение | Рекомендация |
|---|---|
| Число инструментов | немного и по задачам, а не по таблицам БД |
| Результаты | краткие, с id для дальнейшего чтения |
| Большие списки | лимит и курсор |
| Изменения | отдельные инструменты, чтобы клиент мог спросить разрешение |
| Ошибки | `ToolError` с понятной подсказкой |
| Секреты | через окружение, не в аргументах |

## Доставка и эксплуатация

- Версия сервера и совместимость схем: удаление параметра ломает клиентов.
- Логи — в stderr или файл.
- Для удалённого сервера: аутентификация, TLS, изоляция данных пользователей, лимиты.
- Проверка в CI тестами с in-process клиентом.
- Интерактивная отладка — MCP Inspector (`npx @modelcontextprotocol/inspector`).

> ⚠️ Проверить: удалённый режим и Inspector не запускались.

## Подвохи

- Заметки, добавленные из чужих источников, могут содержать инструкции для модели.
- `LIKE` в SQLite нечувствителен к регистру только для ASCII.
- Соединение SQLite из разных потоков требует `check_same_thread=False` и осторожности с записью.
- Относительный путь к БД создаст пустую базу в неожиданном месте.

## Вопросы с собеседований

<details><summary>1. Чем ресурс отличается от инструмента здесь?</summary>

Ресурс читает заметку по URI, инструмент действует или ищет.

→ [основы](basics.ru.md#сервер)

</details>

<details><summary>2. Почему абсолютные пути в конфигурации?</summary>

Рабочий каталог выбирает клиент.

→ [основы](basics.ru.md#подключение-к-приложениям)

</details>

<details><summary>3. Что защищает от SQL-инъекции?</summary>

Параметризованные запросы.

→ [продвинутая](advanced.ru.md#недоверенные-аргументы)

</details>

<details><summary>4. Зачем экранировать `%`?</summary>

Иначе это подстановочный знак.

→ [продвинутая](advanced.ru.md#недоверенные-аргументы)

</details>

<details><summary>5. Где реализовать read-only?</summary>

На сервере.

→ [продвинутая](advanced.ru.md#только-чтение)

</details>

<details><summary>6. По чему модель выбирает инструмент?</summary>

По имени, описанию и схеме.

→ [эксперт](expert.ru.md#что-видит-модель)

</details>

<details><summary>7. Почему изменения — отдельными инструментами?</summary>

Клиент может запрашивать разрешение.

→ [эксперт](expert.ru.md#проектирование-поверхности)

</details>

<details><summary>8. Что ломает клиентов при обновлении?</summary>

Удаление или изменение параметров.

→ [эксперт](expert.ru.md#доставка-и-эксплуатация)

</details>

<details><summary>9. Чем опасны чужие заметки?</summary>

Инъекцией инструкций.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Что будет с поиском кириллицы в другом регистре через LIKE?</summary>

Не найдётся: регистр игнорируется только для ASCII.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Model Context Protocol](../../modules/09-mcp/overview.ru.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [MCP в Claude](../../../claude/modules/08-mcp/overview.ru.md)

## Источники

- [Build an MCP server](https://modelcontextprotocol.io/docs/develop/build-server)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [MCP Inspector](https://modelcontextprotocol.io/docs/tools/inspector)
- [Connect Claude Code to tools via MCP](https://code.claude.com/docs/en/mcp)
- [SQLite LIKE](https://www.sqlite.org/lang_expr.html#like)
