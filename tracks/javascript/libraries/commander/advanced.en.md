---
title: "Commander: advanced"
lang: en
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

# Commander: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15, commander 15.1.0.

## Subcommands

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

`command("add <text>")` creates a subcommand with its own arguments, options and `action`; `alias("ls")` sets a synonym. An unknown subcommand is a `commander.unknownCommand` error.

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

A subcommand sees only its own options; `cmd.optsWithGlobals()` adds the parents' options.

## Custom value parsers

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

A parser receives `(value, previous)`: the returned value is stored. `InvalidArgumentError` becomes a user-facing message and the code `commander.invalidArgument`. A repeatable option accumulates values through `previous`.

## Choices and environment variables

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

`Option` gives `choices`, `default`, `env`, `preset`, `conflicts`, `implies`. The value priority: command line → environment variable → default; the source is found with `getOptionValueSource`.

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

`requiredOption` demands a value; `conflicts` forbids a combination of options.

## Errors and exit codes

`exitOverride()` replaces `process.exit` with a `CommanderError` exception (fields `code`, `exitCode`, `message`). Error and help output is redefined with `configureOutput({ writeOut, writeErr })`. This is how a CLI is tested without ending the process.

## Async actions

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

For `async` actions call `parseAsync` and await the result.

## Hooks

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

`hook("preAction" | "postAction", fn)` runs around the action — handy for logging and initialization.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)
- [Project: a Node.js CLI utility](../../projects/cli-tool/overview.en.md)

## Sources

- [Commander.js: README](https://github.com/tj/commander.js#readme)
- [Commander.js: CHANGELOG](https://github.com/tj/commander.js/blob/master/CHANGELOG.md)
