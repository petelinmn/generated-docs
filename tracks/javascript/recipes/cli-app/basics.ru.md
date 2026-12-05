---
title: "Консольная утилита: минимальное решение"
lang: ru
track: javascript
kind: recipe
doc: basics
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Консольная утилита: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Версия: Node.js 24.15. Минимальное решение — один файл.

## Разбор аргументов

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

`parseArgs` читает `process.argv.slice(2)` (по умолчанию), возвращает `values` (опции) и `positionals`. Тип каждой опции объявляется явно: `boolean` или `string`; `short` задаёт короткое имя, `default` — значение по умолчанию. Числа приходят строками, их проверяют сами.

## Вывод и код возврата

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


- `console.log` пишет в stdout, `console.error` — в stderr; их можно разделить перенаправлением (`> out.txt`, `2> err.txt`):

```console
$ node -e "console.log('data'); console.error('diagnostics')"
data
diagnostics
[exit code 0]
```


- Код возврата: 0 — успех, 2 — ошибка использования, 1 — прочие сбои.
- Неизвестный параметр `parseArgs` по умолчанию отвергает ошибкой (в последнем запуске показано необработанное исключение; в продакшене её перехватывают, см. [продвинутый уровень](advanced.ru.md)).

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [Commander](../../libraries/commander/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)

## Источники

- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
- [Node.js: process.exitCode](https://nodejs.org/api/process.html#processexitcode_1)
- [Node.js: console](https://nodejs.org/api/console.html)
