---
title: "Commander: expert"
lang: en
track: javascript
kind: library
doc: expert
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Commander: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15, commander 15.1.0.

## Reference

| Area | Features |
|---|---|
| Command | `new Command(name)`, `description`, `version`, `alias`, `summary`, `command`, `addCommand`, `action`, `hook` |
| Arguments | `argument("<a>")`, `argument("[a]")`, `<a...>`, an argument default and parser |
| Options | `option(flags, description, parser, default)`, `requiredOption`, `addOption(new Option(...))`, `--no-*` |
| `Option` | `choices`, `default`, `env`, `preset`, `argParser`, `conflicts`, `implies`, `hideHelp`, `makeOptionMandatory` |
| Parsing | `parse`, `parseAsync`, `{ from: "node" \| "electron" \| "user" }`, `allowUnknownOption`, `allowExcessArguments`, `passThroughOptions`, `enablePositionalOptions` |
| Result | `opts()`, `optsWithGlobals()`, `args`, `getOptionValue`, `getOptionValueSource` |
| Help | `helpInformation`, `outputHelp`, `addHelpText`, `helpOption`, `showHelpAfterError`, `showSuggestionAfterError`, `configureHelp` |
| Output and exit | `exitOverride`, `configureOutput`, `CommanderError`, `InvalidArgumentError` |

```js
import { Command, Option, InvalidArgumentError } from "commander";
const c = new Command();
const names = ["hook", "addCommand", "alias", "helpOption", "addHelpText", "showHelpAfterError", "showSuggestionAfterError",
  "passThroughOptions", "enablePositionalOptions", "combineFlagAndOptionalValue", "optsWithGlobals", "getOptionValueSource",
  "setOptionValueWithSource", "allowUnknownOption", "allowExcessArguments", "exitOverride", "configureOutput", "configureHelp",
  "createCommand", "copyInheritedSettings", "summary", "nameFromFilename", "executableDir", "parseAsync", "outputHelp", "helpInformation"];
console.log(names.filter((n) => typeof c[n] !== "function"));
const o = new Option("-x");
console.log(["preset", "argParser", "hideHelp", "makeOptionMandatory", "implies", "conflicts", "env", "choices", "default"].filter((n) => typeof o[n] !== "function"));
```

```text
[]
[]
```

Empty arrays — all the listed methods exist in version 15.1.0.

## Internals

`Command` keeps lists of options, arguments and subcommands. `parse` splits `argv` into options and arguments, finds a subcommand by name, calls the value parsers, checks required and conflicting options and calls `action`. A user error goes through `error()`: printing to `writeErr` and `process.exit` (or `CommanderError` when `exitOverride` is on). For standalone executable subcommands there is a separate file-launching mechanism — `executableDir`.

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const p = make("u").allowUnknownOption().argument("[rest...]").action((rest) => console.log(rest));
p.parse(["--zz", "q"], { from: "user" });

const t = make("t").option("-a").passThroughOptions().argument("<cmd>").argument("[args...]").action((cmd, args) => console.log(cmd, args));
t.parse(["-a", "git", "--version"], { from: "user" });
```

```text
[ '--zz', 'q' ]
git [ '--version' ]
```

## Gotchas

- **`parse()` without `{ from: "user" }`** drops the first two items — in tests two arguments will be lost.
- **Excess arguments are an error** (`commander.excessArguments`): if you need any, declare `[rest...]` or `allowExcessArguments()`.
- **An unknown option is an error** until `allowUnknownOption()` is called.
- **Subcommand options are not visible to the parent** (and vice versa): use `optsWithGlobals()` or `enablePositionalOptions()`.
- **An async action and `parse`**: an error in `async` stays unhandled — `parseAsync` is needed.
- **Printing from an action is not captured by `configureOutput`** — it controls only the library's own output.

## Trade-offs and alternatives

- **`util.parseArgs`** is built into Node.js: no subcommands or help, but no dependencies.
- **yargs**, **oclif**, **cac**, **citty** — other CLI frameworks with similar ideas; oclif is for large plugin-based CLIs.
- **Manual parsing** — only for one or two flags.

## Interview questions

<details><summary>1. What does `parse` take by default?</summary>

The full `process.argv`: the first two items are the paths to `node` and to the script. For an "arguments only" array you need `{ from: "user" }`.

→ [basics](basics.en.md#arguments-and-options)

</details>

<details><summary>2. How do you define a numeric option?</summary>

A value parser as the third argument: `.option("-n, --top <n>", "desc", Number, 10)`; to validate, throw `InvalidArgumentError`.

→ [advanced](advanced.en.md#custom-value-parsers)

</details>

<details><summary>3. What does `--no-color` do?</summary>

It creates a boolean option `color` that is `true` by default; the `--no-color` flag makes it `false`.

→ [basics](basics.en.md#flags-and-negation)

</details>

<details><summary>4. How does a repeatable option collect values?</summary>

A parser with a second parameter `previous`: `(v, prev) => prev.concat(v)` and an initial value `[]`.

→ [advanced](advanced.en.md#custom-value-parsers)

</details>

<details><summary>5. How does `argument("<x>")` differ from `[x]`?</summary>

`<x>` is required, `[x]` is optional; `<x...>`/`[x...]` collect the rest into an array.

→ [basics](basics.en.md#arguments-and-options)

</details>

<details><summary>6. How do you test a CLI without ending the process?</summary>

`exitOverride()` turns the exit into a `CommanderError` exception with `code` and `exitCode`; error output is intercepted with `configureOutput`.

→ [advanced](advanced.en.md#errors-and-exit-codes)

</details>

<details><summary>7. Where does an option value come from: a flag, the environment or a default?</summary>

Priority: command line → `env()` → `default`; the source is given by `getOptionValueSource`.

→ [advanced](advanced.en.md#choices-and-environment-variables)

</details>

<details><summary>8. What does `parseAsync` do?</summary>

It waits for async `action`s and hooks; with plain `parse` a rejected promise stays unhandled.

→ [advanced](advanced.en.md#async-actions)

</details>

<details><summary>9. How do you pass the "rest" of a command on (like `git --version`)?</summary>

`passThroughOptions()` on the command: options after the first argument are not parsed and go to the arguments.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why `optsWithGlobals()`?</summary>

A subcommand sees only its own options; `optsWithGlobals()` merges them with its parents' options.

→ [advanced](advanced.en.md#subcommands)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Project: a Node.js CLI utility](../../projects/cli-tool/overview.en.md)
- Analogues: [Python: Typer](../../../python/libraries/typer/overview.en.md), [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)

## Sources

- [Commander.js: README](https://github.com/tj/commander.js#readme)
- [Commander.js: CHANGELOG](https://github.com/tj/commander.js/blob/master/CHANGELOG.md)
- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
