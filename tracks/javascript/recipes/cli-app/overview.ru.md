---
title: "Рецепт: консольная утилита"
lang: ru
track: javascript
kind: recipe
doc: overview
slug: cli-app
part: 2
levels: [1, 2, 3, 4, 5]
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-17
---

# Рецепт: консольная утилита

🌐 **Русский** · [English](overview.en.md)

> Рецепт: консольная утилита на Node.js — разбор аргументов, вывод, коды возврата, конвейеры, тесты и установка как команды.

## Коротко

Хорошая CLI-утилита ведёт себя как стандартные программы Unix: результат — в stdout, диагностика — в stderr, успех — код 0, ошибка использования — 2, и читает данные из stdin, если файл не указан. Для этого хватает встроенного `util.parseArgs`; для сложных интерфейсов берут [commander](../../libraries/commander/overview.ru.md).

## Ключевые идеи

- Аргументы: `node:util` `parseArgs` — опции, короткие имена, позиционные.
- stdout — данные, stderr — сообщения; код возврата сообщает результат.
- Логика в `main(argv)`, запуск — отдельно: так утилиту можно тестировать.
- stdin позволяет работать в конвейере.
- `process.exitCode` вместо `process.exit()`.
- Справка `--help` и понятные сообщения об ошибках.
- Поле `bin` делает файл командой.

## Минимальное решение

```js
#!/usr/bin/env node
import { parseArgs } from "node:util";

const { values, positionals } = parseArgs({
  options: {
    upper: { type: "boolean", short: "u", default: false },
    times: { type: "string", short: "n", default: "1" },
  },
  allowPositionals: true,
});

const times = Number(values.times);
if (!Number.isInteger(times) || times < 1) {
  console.error(`error: --times must be a positive integer, got "${values.times}"`);
  process.exit(2);                                  // 2: usage error
}
const text = positionals.join(" ") || "hello";
for (let i = 0; i < times; i++) console.log(values.upper ? text.toUpperCase() : text);
```

```console
$ node cli.mjs -u -n 2 hi there
HI THERE
HI THERE
[exit code 0]
```
```console
$ node cli.mjs
hello
[exit code 0]
```
```console
$ node cli.mjs -n zero
error: --times must be a positive integer, got "zero"
[exit code 2]
```
```console
$ node cli.mjs --bogus
node:internal/util/parse_args/parse_args:102
      throw new ERR_PARSE_ARGS_UNKNOWN_OPTION(
            ^

TypeError [ERR_PARSE_ARGS_UNKNOWN_OPTION]: Unknown option '--bogus'. To specify a positional argument starting with a '-', place it at the end of the command after '--', as in '-- "--bogus"
  code: 'ERR_PARSE_ARGS_UNKNOWN_OPTION'
}

Node.js v24.15.0
[exit code 1]
```


## Когда применять и когда нет

| Ситуация | Решение |
|---|---|
| Небольшая утилита с несколькими флагами | `parseArgs` |
| Вложенные подкоманды, автосправка | [commander](../../libraries/commander/overview.ru.md) |
| Интерактивный интерфейс | отдельные библиотеки запросов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное решение: `parseArgs`, stdout/stderr, код возврата |
| [2. Продвинутая теория](advanced.ru.md) | готовое к продакшену: подкоманды, stdin и конвейеры, ошибки, справка, `bin` в package.json, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript recipes/cli-app level 6` |

## Связанные материалы

- [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)
- [Commander](../../libraries/commander/overview.ru.md)
- [Рецепт: конфигурация из окружения](../config-from-env/overview.ru.md)
- [Проект: консольная утилита на Node.js](../../projects/cli-tool/overview.ru.md)
