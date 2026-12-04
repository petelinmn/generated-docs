---
title: "Commander: продвинутая теория"
lang: ru
track: javascript
kind: library
doc: advanced
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Commander: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15, commander 15.1.0.

## Подкоманды

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("notes");
program.command("add <text>").option("-t, --tag <tag>").action((text, o) => console.log("add", text, o));
program.command("list").alias("ls").action(() => console.log("list"));

program.parse(["add", "buy milk", "-t", "home"], { from: "user" });
program.parse(["ls"], { from: "user" });
try {
  program.parse(["nope"], { from: "user" });
} catch (e) {
  console.log(e.code);
}
```

```text
add buy milk { tag: 'home' }
list
stderr: error: unknown command 'nope'
commander.unknownCommand
```

`command("add <text>")` создаёт подкоманду со своими аргументами, опциями и `action`; `alias("ls")` задаёт синоним. Неизвестная подкоманда — ошибка `commander.unknownCommand`.

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("app").option("--verbose");
program.command("run").option("--fast").action((o, cmd) => console.log(o, cmd.optsWithGlobals()));
program.parse(["--verbose", "run", "--fast"], { from: "user" });
```

```text
{ fast: true } { fast: true, verbose: true }
```

Подкоманда видит только свои опции; `cmd.optsWithGlobals()` добавляет опции родителей.

## Свои парсеры значений

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const port = (value) => {
  const n = Number(value);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new InvalidArgumentError("expected 1-65535");
  return n;
};

const p = () => make("srv").option("-p, --port <n>", "port", port, 3000).option("-c, --collect <v>", "repeatable", (v, prev) => prev.concat(v), []);

const a = p(); a.parse(["-p", "8080", "-c", "x", "-c", "y"], { from: "user" }); console.log(a.opts());
try {
  p().parse(["-p", "99999"], { from: "user" });
} catch (e) {
  console.log(e.code);
}
```

```text
{ port: 8080, collect: [ 'x', 'y' ] }
stderr: error: option '-p, --port <n>' argument '99999' is invalid. expected 1-65535
commander.invalidArgument
```

Парсер получает `(значение, предыдущее)`: возвращаемое значение сохраняется. `InvalidArgumentError` превращается в сообщение для пользователя и код `commander.invalidArgument`. Повторяемая опция накапливает значения через `previous`.

## Варианты и переменные окружения

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const build = () =>
  make("c").addOption(new Option("-m, --mode <m>", "mode").choices(["dev", "prod"]).default("dev").env("C_MODE"));

const a = build(); a.parse([], { from: "user" }); console.log(a.opts());

process.env.C_MODE = "prod";
const b = build(); b.parse([], { from: "user" }); console.log(b.opts(), b.getOptionValueSource("mode"));

const c = build(); c.parse(["-m", "dev"], { from: "user" }); console.log(c.opts(), c.getOptionValueSource("mode"));

try {
  build().parse(["-m", "x"], { from: "user" });
} catch (e) {
  console.log(e.message);
}
```

```text
{ mode: 'dev' }
{ mode: 'prod' } env
{ mode: 'dev' } cli
stderr: error: option '-m, --mode <m>' argument 'x' is invalid. Allowed choices are dev, prod.
error: option '-m, --mode <m>' argument 'x' is invalid. Allowed choices are dev, prod.
```

`Option` даёт `choices`, `default`, `env`, `preset`, `conflicts`, `implies`. Приоритет значения: командная строка → переменная окружения → значение по умолчанию; источник узнают через `getOptionValueSource`.

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
try {
  make("c").requiredOption("-k, --key <k>", "API key").parse([], { from: "user" });
} catch (e) {
  console.log(e.code);
}

const c = make("c");
c.addOption(new Option("--a"));
c.addOption(new Option("--c").conflicts("a"));
try {
  c.parse(["--a", "--c"], { from: "user" });
} catch (e) {
  console.log(e.code);
}
```

```text
stderr: error: required option '-k, --key <k>' not specified
commander.missingMandatoryOptionValue
stderr: error: option '--c' cannot be used with option '--a'
commander.conflictingOption
```

`requiredOption` требует значение; `conflicts` запрещает сочетание опций.

## Ошибки и коды выхода

`exitOverride()` заменяет `process.exit` исключением `CommanderError` (поля `code`, `exitCode`, `message`). Вывод ошибок и справки переопределяют через `configureOutput({ writeOut, writeErr })`. Так CLI тестируют без завершения процесса.

## Асинхронные действия

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("job").action(async () => {
  await new Promise((r) => setTimeout(r, 1));
  throw new Error("boom");
});

try {
  await program.parseAsync([], { from: "user" });
} catch (e) {
  console.log("caught:", e.message);
}
```

```text
caught: boom
```

Для `async`-действий вызывайте `parseAsync` и ждите результат.

## Хуки

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("app").option("--verbose");
program.hook("preAction", (_this, action) => console.log("before", action.name()));
program.command("run").action(() => console.log("running"));
program.parse(["run"], { from: "user" });
```

```text
before run
running
```

`hook("preAction" | "postAction", fn)` выполняется вокруг действия — удобно для логирования и инициализации.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [15 · Тестирование](../../modules/15-testing/overview.ru.md)
- [Проект: CLI-утилита на Node.js](../../projects/cli-tool/overview.ru.md)

## Источники

- [Commander.js: README](https://github.com/tj/commander.js#readme)
- [Commander.js: CHANGELOG](https://github.com/tj/commander.js/blob/master/CHANGELOG.md)
