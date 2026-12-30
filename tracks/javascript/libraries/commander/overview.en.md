---
title: "Commander"
lang: en
track: javascript
kind: library
doc: overview
slug: commander
part: 2
levels: [1, 2, 3, 4, 5]
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-17
---

# Commander

🌐 [Русский](overview.ru.md) · **English**

> Commander is a Node.js command-line library: it describes commands, options and arguments, parses `argv`, and prints help and errors.

## In short

Parsing `process.argv` by hand quickly becomes a mess: flags, values, subcommands, help, exit codes. Commander describes the interface declaratively and takes over parsing, validation, `--help` and `--version`.

## Key ideas

- `new Command()` + `.option()`, `.argument()`, `.command()`, `.action()`.
- `parse()` expects the full `process.argv` by default; for tests use `{ from: "user" }`.
- Option values: parsers, defaults, choices, environment variables.
- User errors — a clear message and exit code `1`; in tests `exitOverride()` turns the exit into an exception.
- The library builds help and `--version` itself.
- Keep command logic in a separate function so it can be tested without argument parsing.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| A tool with subcommands, options and help | commander |
| One or two flags | built-in `util.parseArgs` |
| Interactive prompts | a separate prompt library |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | commands, options and arguments, defaults, help, exit codes |
| [2. Advanced theory](advanced.en.md) | subcommands, custom value parsers, choices and environment variables, errors, async actions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript commander level 6` |

## Related materials

- [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)
- [Project: a Node.js CLI utility](../../projects/cli-tool/overview.en.md)
- Analogues: [Python: Typer](../../../python/libraries/typer/overview.en.md), [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)
- [Recipe: a console tool](../../recipes/cli-app/overview.en.md)
