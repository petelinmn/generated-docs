---
title: "Commander: basics"
lang: en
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

# Commander: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Node.js 24.15, commander 15.1.0 (ESM).

## Installation

```console
npm install commander
```

## Arguments and options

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

- `.argument("<files...>")` — a required variadic argument; `[x]` is optional.
- `.option("-n, --top <n>", description, parser, default)` — an option with a value.
- `.action((arguments..., options) => ...)` receives the arguments, then the options object.
- Options are in `program.opts()` or the action's second parameter.

Here and below `make` creates a command with `exitOverride()` and captured error output: this keeps the examples reproducible, and `{ from: "user" }` parses just the array passed. A real program writes `program.parse()` (the default is `process.argv`).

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

## Flags and negation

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

A flag without a value is a boolean option. `--no-color` creates an option `color` that is `true` by default, and `--no-color` makes it `false`. An optional argument `[x]` without a value is `undefined`.

## Help and version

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

`helpInformation()` returns the help text; `--help` prints it and exits. `.version("1.0.0")` adds `-V, --version`.

## Exit codes and errors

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

A missing argument, an unknown option and excess arguments give a `commander.*` error and exit code `1`.

## Related materials

- [Advanced theory](advanced.en.md)
- [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)
- Analogues: [Python: Typer](../../../python/libraries/typer/overview.en.md)

## Sources

- [Commander.js: README](https://github.com/tj/commander.js#readme)
- [Commander.js: API documentation](https://github.com/tj/commander.js/blob/master/Readme.md#quick-start)
- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
