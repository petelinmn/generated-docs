---
title: "Pino"
lang: ru
track: javascript
kind: library
doc: overview
slug: pino
part: 2
levels: [1, 2, 3, 4, 5]
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-17
---

# Pino

🌐 **Русский** · [English](overview.en.md)

> Pino — быстрый логгер для Node.js: пишет каждую запись одной JSON-строкой и выносит тяжёлую обработку в транспорты.

## Коротко

Журнал, который читают программы, должен быть структурированным. Pino пишет JSON-строку на запись: уровень, время, сообщение и произвольные поля. Дочерние логгеры добавляют контекст запроса, `redact` скрывает секреты, транспорты отправляют записи дальше.

## Ключевые идеи

- Запись — JSON: `log.info({ port }, "listening")`.
- Уровни числовые: `trace` 10 … `fatal` 60; порог задаёт `level`.
- `child({ ... })` добавляет поля ко всем записям.
- `redact` скрывает секреты по путям.
- Ошибки логируют под ключом `err`.
- Красивый вывод — только для разработки (`pino-pretty`), в продакшене — сырой JSON.

## Минимальный пример

```js
import pino from "pino";

// capture log lines instead of writing to stdout; no timestamp or pid keeps the output reproducible
const lines = [];
const sink = { write: (s) => lines.push(s.trimEnd()) };
const show = () => console.log(lines.splice(0).join("\n"));
const log = pino({ base: null, timestamp: false }, sink);

log.info("server started");
log.info({ port: 8080 }, "listening");
log.warn({ user: "ann" }, "slow request");
log.error({ code: 500 }, "failed");
show();
```

```text
{"level":30,"msg":"server started"}
{"level":30,"port":8080,"msg":"listening"}
{"level":40,"user":"ann","msg":"slow request"}
{"level":50,"code":500,"msg":"failed"}
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Сервис, чьи журналы собирает система сбора | pino |
| Скрипт на пять строк | `console.log` |
| Нужны текстовые журналы с шаблонами | другой логгер или `pino-pretty` в разработке |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | уровни, формат JSON-строки, объект и сообщение, дочерние логгеры |
| [2. Продвинутая теория](advanced.ru.md) | редактирование секретов, сериализаторы ошибок, форматирование уровней, mixin, свои уровни, транспорты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript pino level 6` |

## Связанные материалы

- [14 · Ошибки и отладка](../../modules/14-errors-and-debugging/overview.ru.md)
- [13 · Event loop и конкурентность](../../modules/13-event-loop-and-concurrency/overview.ru.md)
- Аналоги: [Python: structlog](../../../python/libraries/structlog/overview.ru.md), [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)
- [19 · Производительность и память](../../modules/19-performance-and-memory/overview.ru.md)
