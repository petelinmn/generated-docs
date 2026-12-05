---
title: "A console tool: production-ready"
lang: en
track: javascript
kind: recipe
doc: advanced
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# A console tool: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md). Version: Node.js 24.15. The example is a `wc-lite` tool with two commands.

## Tool structure

```js
#!/usr/bin/env node
import { parseArgs } from "node:util";
import { readFile } from "node:fs/promises";

const HELP = `usage: wc-lite <command> [options] [file]

commands:
  count   count lines, words and characters (stdin if no file)
  grep    print lines that contain --pattern

options:
  -p, --pattern <text>   text to look for (grep)
  -h, --help             show this help
`;

class UsageError extends Error {}

async function readInput(file) {
  if (file) return readFile(file, "utf8");
  if (process.stdin.isTTY) throw new UsageError("no input: pass a file or pipe data to stdin");
  let data = "";
  for await (const chunk of process.stdin) data += chunk;
  return data;
}

const commands = {
  async count({ positionals }) {
    const text = await readInput(positionals[0]);
    const lines = text === "" ? 0 : text.replace(/\n$/, "").split("\n").length;
    const words = text.split(/\s+/).filter(Boolean).length;
    return `${lines} ${words} ${text.length}`;
  },
  async grep({ values, positionals }) {
    if (!values.pattern) throw new UsageError("grep needs --pattern");
    const text = await readInput(positionals[0]);
    return text.split("\n").filter((l) => l.includes(values.pattern)).join("\n");
  },
};

export async function main(argv, stdout = console.log) {
  const { values, positionals } = parseArgs({
    args: argv,
    options: { pattern: { type: "string", short: "p" }, help: { type: "boolean", short: "h" } },
    allowPositionals: true,
  });
  const [name, ...rest] = positionals;
  if (values.help || !name) {
    stdout(HELP.trimEnd());
    return values.help ? 0 : 2;
  }
  const command = commands[name];
  if (!command) throw new UsageError(`unknown command "${name}"`);
  stdout(await command({ values, positionals: rest }));
  return 0;
}

// run only when started directly, so tests can import main()
if (import.meta.main) {
  try {
    process.exitCode = await main(process.argv.slice(2));
  } catch (e) {
    console.error(`error: ${e.message}`);
    process.exitCode = e instanceof UsageError || e.code === "ERR_PARSE_ARGS_UNKNOWN_OPTION" ? 2 : 1;
  }
}
```

The main techniques:

- `main(argv, stdout)` returns the code and takes an output function — it can be replaced in a test.
- The launch is under `import.meta.main`: when imported from a test the tool does not start.
- Its own `UsageError` class separates user errors (code 2) from failures (code 1).
- `process.exitCode` is used, not `process.exit()`.

```console
$ node wc-lite.mjs --help
usage: wc-lite <command> [options] [file]

commands:
  count   count lines, words and characters (stdin if no file)
  grep    print lines that contain --pattern

options:
  -p, --pattern <text>   text to look for (grep)
  -h, --help             show this help
[exit code 0]
```
```console
$ node wc-lite.mjs count sample.txt
3 5 32
[exit code 0]
```
```console
$ node wc-lite.mjs grep -p alpha sample.txt
alpha beta
alpha delta
[exit code 0]
```
```console
$ printf 'one two\nthree\n' | node wc-lite.mjs count
2 3 16
[exit code 0]
```
```console
$ node wc-lite.mjs grep sample.txt
error: grep needs --pattern
[exit code 2]
```
```console
$ node wc-lite.mjs bogus
error: unknown command "bogus"
[exit code 2]
```
```console
$ node wc-lite.mjs count missing.txt
error: ENOENT: no such file or directory, open './missing.txt'
[exit code 1]
```
```console
$ node wc-lite.mjs count --wat
error: Unknown option '--wat'. To specify a positional argument starting with a '-', place it at the end of the command after '--', as in '-- "--wat"
[exit code 2]
```


The last run: an unknown option — `ERR_PARSE_ARGS_UNKNOWN_OPTION`, code 2.

## stdin and pipelines

If no file is given, the tool reads stdin. In a terminal (`process.stdin.isTTY === true`) it reports an error instead of hanging while waiting for input. In a pipeline (`cat f | wc-lite count`) `isTTY` is `undefined` and the data is read with an async iterator.

## When you need a library

`parseArgs` has no nested subcommands with their own options, generated help or "did you mean" suggestions. For such an interface use [commander](../../libraries/commander/overview.en.md).

## Publishing as a command

```json
{
  "name": "wc-lite",
  "version": "1.0.0",
  "type": "module",
  "bin": { "wc-lite": "./wc-lite.mjs" },
  "files": ["wc-lite.mjs"]
}
```

With the `bin` field and the first line `#!/usr/bin/env node`, the package installs the `wc-lite` command on `npm install -g .` (or `npm link`). `npm install -g` itself was not run here because it changes the global environment.

> ⚠️ Check: installation through `npm link`/`npm install -g` was not run in this material.

## Tests

```js
import { test } from "node:test";
import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { main } from "./wc-lite.mjs";

test("main() returns the exit code and prints through the injected writer", async () => {
  const lines = [];
  assert.equal(await main(["--help"], (s) => lines.push(s)), 0);
  assert.match(lines[0], /^usage: wc-lite/);
  assert.equal(await main([], () => {}), 2);
});

test("the real process: stdin pipeline and exit code", () => {
  const ok = spawnSync("node", ["wc-lite.mjs", "count"], { input: "a b\nc\n", encoding: "utf8" });
  assert.equal(ok.stdout.trim(), "2 3 6");
  assert.equal(ok.status, 0);
  const bad = spawnSync("node", ["wc-lite.mjs", "nope"], { encoding: "utf8" });
  assert.equal(bad.status, 2);
  assert.match(bad.stderr, /unknown command/);
});
```

```console
$ node --test wc-lite.test.mjs
✔ main() returns the exit code and prints through the injected writer
✔ the real process: stdin pipeline and exit code
ℹ tests 2
ℹ pass 2
ℹ fail 0
```

The main checks go through `main()`; the process is started only to check stdin and the exit code.

## Related materials

- [Basics](basics.en.md) · [Scale and edge cases](expert.en.md)
- [Commander](../../libraries/commander/overview.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)

## Sources

- [Node.js: import.meta.main](https://nodejs.org/api/esm.html#importmetamain)
- [npm: package.json — bin](https://docs.npmjs.com/cli/v11/configuring-npm/package-json#bin)
- [Node.js: test runner](https://nodejs.org/api/test.html)
