---
title: "Recipe: a console tool"
lang: en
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

# Recipe: a console tool

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a console tool on Node.js — argument parsing, output, exit codes, pipelines, tests and installation as a command.

## In short

A good CLI behaves like standard Unix programs: the result goes to stdout, diagnostics to stderr, success is exit code 0, a usage error is 2, and it reads from stdin when no file is given. The built-in `util.parseArgs` is enough for that; for complex interfaces take [commander](../../libraries/commander/overview.en.md).

## Key ideas

- Arguments: `node:util` `parseArgs` — options, short names, positionals.
- stdout is data, stderr is messages; the exit code reports the result.
- Logic in `main(argv)`, launch separately: that makes the tool testable.
- stdin lets it work in a pipeline.
- `process.exitCode` instead of `process.exit()`.
- `--help` and clear error messages.
- The `bin` field turns a file into a command.

## Minimal solution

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


## When to use and when not

| Situation | Solution |
|---|---|
| A small tool with a few flags | `parseArgs` |
| Nested subcommands, generated help | [commander](../../libraries/commander/overview.en.md) |
| An interactive interface | separate prompt libraries |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal solution: `parseArgs`, stdout/stderr, exit code |
| [2. Advanced theory](advanced.en.md) | production-ready: subcommands, stdin and pipelines, errors, help, `bin` in package.json, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript recipes/cli-app level 6` |

## Related materials

- [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)
- [Commander](../../libraries/commander/overview.en.md)
- [Recipe: configuration from the environment](../config-from-env/overview.en.md)
- [Project: a Node.js console tool](../../projects/cli-tool/overview.en.md)
