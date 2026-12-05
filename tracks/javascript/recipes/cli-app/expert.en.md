---
title: "A console tool: scale and edge cases"
lang: en
track: javascript
kind: recipe
doc: expert
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# A console tool: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimal](basics.en.md) and [production solution](advanced.en.md). Version: Node.js 24.15.

## parseArgs reference

```js
import { parseArgs } from "node:util";

const config = { options: { name: { type: "string" }, tag: { type: "string", multiple: true }, "dry-run": { type: "boolean" } }, allowPositionals: true };
console.log(parseArgs({ ...config, args: ["--name=x", "--tag", "a", "--tag", "b", "--dry-run", "--", "--literal"] }));
console.log(parseArgs({ ...config, args: ["--no-dry-run"], allowNegative: true }).values);
try {
  parseArgs({ ...config, args: ["--wat"] });
} catch (e) {
  console.log(e.code);
}
console.log(parseArgs({ ...config, args: ["--wat", "x"], strict: false }).values);
```

```text
{
  values: [Object: null prototype] {
    name: 'x',
    tag: [ 'a', 'b' ],
    'dry-run': true
  },
  positionals: [ '--literal' ]
}
[Object: null prototype] { 'dry-run': false }
ERR_PARSE_ARGS_UNKNOWN_OPTION
[Object: null prototype] { wat: true }
```

| Feature | Behaviour |
|---|---|
| `type` | `"boolean"` or `"string"` |
| `short` | one character: `-n` |
| `multiple` | values are collected into an array |
| `default` | the value when the option is absent |
| `allowPositionals` | allows unnamed arguments |
| `strict` | `true` (default): unknown is an error; `false` — ignored |
| `allowNegative` | `--no-<name>` sets a boolean to `false` |
| `tokens` | detailed parsing for your own checks |
| `--` | everything after it is positional |

## Signals

```js
import { spawn } from "node:child_process";

const src = `
  process.on("SIGINT", () => { console.log("cleanup"); process.exit(130); });
  setInterval(() => {}, 1000);
  console.log("ready");
`;
const child = spawn(process.execPath, ["-e", src]);
let out = "";
child.stdout.on("data", (d) => {
  out += d;
  if (out.includes("ready")) child.kill("SIGINT");
});
child.on("close", (code, signal) => console.log(JSON.stringify(out), code, signal));
```

```console
"ready\ncleanup\n" 130 null
```

On `Ctrl+C` the process receives `SIGINT`. The handler cleans up and exits with code 130 (128 + 2). Without a handler the process terminates by default. The example was run in a Linux container: on Windows `child.kill("SIGINT")` terminates the process without calling the handler.

## Colour and the terminal

```js
import { styleText } from "node:util";
console.log(JSON.stringify(styleText("red", "error")));
console.log(JSON.stringify(styleText(["bold", "green"], "ok")));
console.log(process.stdout.isTTY, process.stdout.hasColors?.());
```

```text
"error"
"ok"
undefined undefined
```

`util.styleText` takes into account whether the stream is a terminal and the `NO_COLOR`/`FORCE_COLOR` variables; here the output is redirected, so no colour was added.

> ⚠️ Check: check the `styleText` behaviour with `validateStream` in your Node.js version against the documentation.

## Gotchas

- **`process.exit()` loses output:**

```js
// process.exit() cuts pending output and cleanup; process.exitCode lets the loop drain
import { spawnSync } from "node:child_process";
const code = (src) => spawnSync(process.execPath, ["-e", src], { encoding: "utf8" });

const a = code(`process.stdout.write("x".repeat(100000) + "\\n"); process.exitCode = 3;`);
console.log("exitCode:", a.status, "bytes:", a.stdout.length);
const b = code(`setTimeout(() => console.log("late"), 50); process.exit(4);`);
console.log("exit():", b.status, JSON.stringify(b.stdout));
```

```text
exitCode: 3 bytes: 100001
exit(): 4 ""
```

In the first run all the output and code 3 were kept, in the second the deferred `console.log` is lost: code 4, empty output.

- **Numbers arrive as strings**: `Number(values.times)` and a `Number.isInteger` check.
- **Terminal input**: without an `isTTY` check the tool hangs waiting for stdin.
- **An uncaught exception** prints a stack instead of a clear message: catch errors at the top level.
- **Relative paths** are counted from the current directory, not from the script directory.

## Trade-offs and alternatives

- **`parseArgs`** — no dependencies but minimal.
- **commander, yargs, citty** — subcommands, help, suggestions.
- **Another language** (Go, Rust) — one binary without Node.js; for tools installed on other people's machines.
- **`node --run`/npm scripts** — for a project's internal tasks, not for distributed tools.

## Interview questions

<details><summary>1. Why write errors to stderr and not stdout?</summary>

stdout is the result that can go through a pipeline (`| grep`); stderr is diagnostics that does not corrupt the data.

→ [basics](basics.en.md#output-and-the-exit-code)

</details>

<details><summary>2. What do exit codes 0, 1, 2 mean?</summary>

0 — success; 1 — a general runtime error; 2 — a usage error (wrong arguments) by the Unix tool convention.

→ [basics](basics.en.md#output-and-the-exit-code)

</details>

<details><summary>3. Why is `process.exitCode` better than `process.exit()`?</summary>

`exit()` stops at once: pending output and cleanup are lost; `exitCode` lets the event loop finish by itself.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>4. How do you detect that data comes through a pipeline?</summary>

`process.stdin.isTTY` is `true` in a terminal and `undefined` when stdin is redirected.

→ [advanced](advanced.en.md#stdin-and-pipelines)

</details>

<details><summary>5. How do you test a CLI without starting a process?</summary>

Move the logic into `main(argv, stdout)` that returns the code; the launch itself goes under `import.meta.main`. One or two tests start the real process via `spawnSync`.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>6. Why the `bin` field in package.json?</summary>

It turns the file into an executable command on `npm install -g` or `npm link`; the line `#!/usr/bin/env node` is needed.

→ [advanced](advanced.en.md#publishing-as-a-command)

</details>

<details><summary>7. What does `--` do in arguments?</summary>

Everything after it is positional, even if it starts with a dash.

→ [expert](expert.en.md#parseargs-reference)

</details>

<details><summary>8. How do you handle Ctrl+C?</summary>

Subscribe to `SIGINT`, clean up and exit with code 130 (128 + the signal number).

→ [expert](expert.en.md#signals)

</details>

<details><summary>9. When to take commander instead of `parseArgs`?</summary>

When you need subcommands with their own options, generated help and suggestions; `parseArgs` is enough for small tools.

→ [advanced](advanced.en.md#when-you-need-a-library)

</details>

<details><summary>10. Why turn colour off outside a terminal?</summary>

Escape sequences end up in files and pipelines; `styleText` takes the stream and environment variables into account.

→ [expert](expert.en.md#colour-and-the-terminal)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [Commander](../../libraries/commander/overview.en.md)
- [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)

## Sources

- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
- [Node.js: util.styleText](https://nodejs.org/api/util.html#utilstyletextformat-text-options)
- [Node.js: signals](https://nodejs.org/api/process.html#signal-events)
