---
title: "Commander: базовая теория"
lang: ru
track: javascript
kind: library
doc: basics
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Commander: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Node.js 24.15, commander 15.1.0 (ESM).

## Установка

```console
npm install commander
```

## Аргументы и опции

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("wordstat")
  .argument("<files...>", "files to read")
  .option("-n, --top <n>", "how many words to show", Number, 10)
  .option("--json", "print JSON")
  .option("--no-color", "disable colors")
  .action((files, options) => console.log(files, options));

program.parse(["a.txt", "b.txt", "-n", "3", "--json"], { from: "user" });
```

```text
[ 'a.txt', 'b.txt' ] { top: 3, color: true, json: true }
```

- `.argument("<files...>")` — обязательный вариативный аргумент; `[x]` — необязательный.
- `.option("-n, --top <n>", описание, парсер, значение_по_умолчанию)` — опция со значением.
- `.action((аргументы..., options) => ...)` получает аргументы, затем объект опций.
- Опции — в `program.opts()` или вторым параметром действия.

Здесь и далее `make` создаёт команду с `exitOverride()` и перехватом вывода ошибок: так примеры воспроизводимы, а `{ from: "user" }` разбирает только переданный массив. В реальной программе пишут `program.parse()` (по умолчанию — `process.argv`).

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const p = make("x").argument("<a>").action((a) => console.log(a));
p.parse(["node", "script.js", "value"]);               // default: from "node" (argv with node and script)
make("y").argument("<a>").action((a) => console.log(a)).parse(["value"], { from: "user" });
```

```text
value
value
```

## Флаги и отрицание

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const a = make("a").option("--no-color"); a.parse([], { from: "user" }); console.log(a.opts());
const b = make("b").option("--no-color"); b.parse(["--no-color"], { from: "user" }); console.log(b.opts());
const c = make("c").option("-v, --verbose").argument("[x]").action((x, o) => console.log(x, o)); c.parse(["-v"], { from: "user" });
```

```text
{ color: true }
{ color: false }
undefined { verbose: true }
```

Флаг без значения — булева опция. `--no-color` создаёт опцию `color` со значением `true` по умолчанию, а `--no-color` переводит её в `false`. Необязательный аргумент `[x]` без значения — `undefined`.

## Справка и версия

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("wordstat")
  .description("Count words in files")
  .version("1.0.0")
  .argument("<files...>", "files to read")
  .option("-n, --top <n>", "how many words to show", Number, 10)
  .option("--json", "print JSON");

console.log(program.helpInformation());
```

```text
Usage: wordstat [options] <files...>

Count words in files

Arguments:
  files          files to read

Options:
  -V, --version  output the version number
  -n, --top <n>  how many words to show (default: 10)
  --json         print JSON
  -h, --help     display help for command
```

`helpInformation()` возвращает текст справки; `--help` печатает его и завершает программу. `.version("1.0.0")` добавляет `-V, --version`.

## Коды выхода и ошибки

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const build = () => make("w").argument("<file>").option("-n, --top <n>").action(() => {});

for (const argv of [[], ["f", "--bad"], ["a", "b"], ["f", "-n"]]) {
  try {
    build().parse(argv, { from: "user" });
  } catch (e) {
    console.log(e.code, e.exitCode);
  }
}
```

```text
stderr: error: missing required argument 'file'
commander.missingArgument 1
stderr: error: unknown option '--bad'
commander.unknownOption 1
stderr: error: too many arguments. Expected 1 argument but got 2: a, b.
commander.excessArguments 1
stderr: error: option '-n, --top <n>' argument missing
commander.optionMissingArgument 1
```

Нехватка аргумента, неизвестная опция и лишние аргументы дают ошибку `commander.*` и код выхода `1`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)
- Аналоги: [Python: Typer](../../../python/libraries/typer/overview.ru.md)

## Источники

- [Commander.js: README](https://github.com/tj/commander.js#readme)
- [Commander.js: документация по API](https://github.com/tj/commander.js/blob/master/Readme.md#quick-start)
- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
