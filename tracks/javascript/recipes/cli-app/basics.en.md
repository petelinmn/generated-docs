---
title: "A console tool: minimal"
lang: en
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

# A console tool: minimal

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Version: Node.js 24.15. The minimal solution is one file.

## Parsing arguments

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

`parseArgs` reads `process.argv.slice(2)` (by default) and returns `values` (options) and `positionals`. The type of each option is declared explicitly: `boolean` or `string`; `short` sets the short name, `default` the default value. Numbers arrive as strings, you check them yourself.

## Output and the exit code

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


- `console.log` writes to stdout, `console.error` to stderr; they can be separated by redirection (`> out.txt`, `2> err.txt`):

```console
$ node -e "console.log('data'); console.error('diagnostics')"
data
diagnostics
[exit code 0]
```


- Exit code: 0 — success, 2 — a usage error, 1 — other failures.
- An unknown option is rejected by `parseArgs` with an error by default (the last run shows an unhandled exception; in production it is caught, see the [advanced level](advanced.en.md)).

## Related materials

- [Advanced level](advanced.en.md)
- [Commander](../../libraries/commander/overview.en.md)
- [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)

## Sources

- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
- [Node.js: process.exitCode](https://nodejs.org/api/process.html#processexitcode_1)
- [Node.js: console](https://nodejs.org/api/console.html)
