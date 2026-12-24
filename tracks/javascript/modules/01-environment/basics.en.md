---
title: "Environment and tools: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 01-environment
part: 1
tags: [nodejs, npm, package-json, repl, process-argv, esm, node-test, env-file]
versions: "Node.js 24.15 LTS, npm 11.12"
status: draft
updated: 2026-11-23
---

# Environment and tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** a terminal and a text editor · **Time:** ~1.5 h

All examples were run on Node.js 24.15 and npm 11.12 (Windows, Git Bash). On other systems the output of paths and separators may differ.

## What this module is about

Any code has to run somewhere, and the first step in JavaScript is to set up the environment: run Node.js, describe a project through `package.json`, connect modules and tests. The module opens the track, so the reader needs only a terminal and a text editor. The running example further on is calculating an online-shop order: here the function that adds tax appears.

By the end of the module the reader can:

- run code in Node.js in three ways: an expression, a file and the REPL;
- describe a project in `package.json` and run scripts through `npm run`;
- tell ES modules and CommonJS apart;
- read command-line arguments and variables from `.env`, write a test on `node:test`.

## Why it matters

Any code has to run somewhere. JavaScript has two main hosts: the browser and Node.js. Node.js is easier to start with: it needs no HTML page and no server, just a file and a terminal. All examples in this track run in Node.js.

## Checking the installation

```text
$ node -v
v24.15.0
$ npm -v
11.12.1
```

Node.js is installed with the installer from nodejs.org or with a version manager (`nvm`, `fnm`); npm comes with it. For learning, take an LTS (long-term support) version.

## Three ways to run code

**An expression from the command line.** `-p` prints the result, `-e` only executes:

```text
$ node -p "1 + 1"
2
$ node -e "console.log(typeof window, typeof globalThis, typeof process)"
undefined object object
```

This shows the main difference from the browser: `window` is not defined, while `globalThis` and `process` exist.

**A file.** Create `args.js`:

```js
console.log(process.argv.slice(2));
console.log(typeof require, typeof module);
```

```text
$ node args.js a --flag=1 "b c"
[ 'a', '--flag=1', 'b c' ]
function object
```

`process.argv` is the array of arguments: positions 0 and 1 hold the paths to Node.js and to the script, so `slice(2)` keeps only the user's arguments. A quoted argument (`"b c"`) arrives as one string.

**The REPL (interactive console).** The command `node` with no arguments opens the `>` prompt, where every expression is executed and printed at once:

```text
$ node
> [1, 2, 3].map(n => n * 2)
[ 2, 4, 6 ]
> .exit
```

The line `Welcome to Node.js v24.15.0.` is printed at startup. The REPL is handy for quick checks.

## package.json

The `package.json` file describes a project. Create it with `npm init -y` (default answers):

```json
{
  "name": "js01",
  "version": "1.0.0",
  "description": "",
  "main": "args.js",
  "scripts": {
    "test": "echo \"Error: no test specified\" && exit 1"
  },
  "keywords": [],
  "author": "",
  "license": "ISC",
  "type": "commonjs"
}
```

The name comes from the folder name and `main` from the first file found. The main fields:

- `scripts` — named commands, run with `npm run <name>`; `npm test` is a shortcut for `npm run test`.
- `type` — the format of `.js` files: `"commonjs"` (as in this experiment) or `"module"`.
- `dependencies`/`devDependencies` — dependencies that appear after `npm install <package>` (no packages were installed in this experiment).

## ES modules and CommonJS

Turn on the modern module format: `npm pkg set type=module` changes `package.json`. Now `.js` is an ES module:

```js
// esm.js
import { argv } from 'node:process';
console.log(typeof require, typeof module);
console.log(import.meta.filename.endsWith('esm.js'), import.meta.dirname === process.cwd());
const r = await Promise.resolve('top-level await works');
console.log(r);
console.log(this);
```

```text
$ node esm.js
undefined undefined
true true
top-level await works
undefined
```

- `require` and `module` are not defined in ESM.
- `import.meta.filename` and `import.meta.dirname` give the path to the file and to its folder.
- `await` works at the top level of a file without an `async` wrapper.
- `this` at the top level of a module is `undefined`.

If you write `const fs = require('node:fs')` in such a project, you get an error:

```text
ReferenceError: require is not defined in ES module scope, you can use import instead
```

For the old format you can rename the file to `.cjs`: it is always read as CommonJS, and `require` works in it. A `.mjs` file is always read as ESM. More about the differences in the [advanced theory](advanced.en.md#esm-and-commonjs-differences).

## Scripts and built-in Node.js features

Scripts in `package.json` and the built-in test runner:

```js
// tests/a.test.js
import { test } from 'node:test';
import assert from 'node:assert/strict';
test('sum', () => { assert.equal(1 + 1, 2); });
```

```text
$ npm pkg set scripts.test="node --test"
$ npm test
> js01@1.0.0 test
> node --test

✔ sum (0.5892ms)
ℹ tests 1
ℹ pass 1
ℹ fail 0
```

`node --test` finds `*.test.js` files and files in `test`/`tests` folders itself and runs them. Other useful built-in features:

```text
$ node --run hi          # run the script hi from package.json without npm
hi from script
$ printf 'GREETING=hi\nN=5\n' > .env
$ node --env-file=.env -p "process.env.GREETING + process.env.N"
hi5
```

`--env-file` loads environment variables from a file. Values are always strings: `N=5` arrives as `'5'`. A `.env` file with secrets must not be added to Git.

## An analogy: a workshop and its instruction sheet

Node.js is a workshop with tools: by itself it does nothing until it is given an order (a file). `package.json` is the sheet on the workshop door: what the project is called, which commands are customary here (`scripts`), which supplies are needed (dependencies) and in what format the drawings are stored (`type`). Environment variables are like notes on the wall: everyone reads them, but each note is just text.

```mermaid
flowchart LR
    F["cli.js"] --> N["node"]
    A["argv: 10 5.5 4.5 --rate 8"] --> N
    E[".env: TAX_RATE=20"] -->|"--env-file"| N
    P["package.json: type=module"] --> N
    N --> O["items, net, rate, total"]
```

## A scenario: a console calculation of an order total

The mini-utility `shop-cli` adds up prices from the arguments and adds tax. The rate can be set by the `--rate` flag or by the `TAX_RATE` variable from the `.env` file; the formula itself is moved to the module `price.js` so that a test can check it. All files lie in one folder (Node.js 24.14, `npm init -y` creates the initial `package.json`, after which `type` and `scripts` are set in it). The lines `// name` separate the files:

```js
// package.json
{
  "name": "shop-cli",
  "version": "1.0.0",
  "type": "module",
  "scripts": { "total": "node cli.js", "test": "node --test" }
}

// price.js
// Pure function: easy to test without running the CLI.
export function withTax(net, ratePercent) {
  return Math.round(net * (1 + ratePercent / 100) * 100) / 100;
}

// cli.js
import { parseArgs } from 'node:util';
import { withTax } from './price.js';

const { values, positionals } = parseArgs({
  allowPositionals: true,
  options: { rate: { type: 'string', short: 'r' } },
});

// Values from .env or flags are always strings.
const rate = Number(values.rate ?? process.env.TAX_RATE ?? 0);
const net = positionals.map(Number).reduce((a, b) => a + b, 0);
console.log(`items: ${positionals.length}, net: ${net}, rate: ${rate}%, total: ${withTax(net, rate)}`);

// tests/price.test.js
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { withTax } from '../price.js';

test('adds tax and rounds to cents', () => {
  assert.equal(withTax(10, 20), 12);
  assert.equal(withTax(19.99, 7.5), 21.49);
});

// .env
TAX_RATE=20
```

```text
$ node cli.js 10 5.5 4.5
items: 3, net: 20, rate: 0%, total: 20
$ node --env-file=.env cli.js 10 5.5 4.5
items: 3, net: 20, rate: 20%, total: 24
$ node --env-file=.env cli.js -r 5 10 5.5 4.5
items: 3, net: 20, rate: 5%, total: 21
$ npm run -s total -- 100 --rate 8
items: 1, net: 100, rate: 8%, total: 108
$ node cli.js --bogus 1
TypeError [ERR_PARSE_ARGS_UNKNOWN_OPTION]: Unknown option '--bogus'. To specify a positional argument starting with a '-', place it at the end of the command after '--', as in '-- "--bogus"
$ node -p "Object.keys(require('./price.js'))"
[ 'withTax' ]
$ npm test
✔ adds tax and rounds to cents (1.3892ms)
ℹ tests 1
ℹ pass 1
ℹ fail 0
```

### Walkthrough

- `"type": "module"` makes `.js` files ES modules: `import` and `export` work, and `require` is not defined in the file. The line `import { withTax } from './price.js'` requires the extension: in ESM it is mandatory.
- Without a flag and without `.env` the rate is 0 and the total is 20: `values.rate ?? process.env.TAX_RATE ?? 0` takes the first defined value. With `--env-file=.env` Node.js adds `TAX_RATE=20` to `process.env`, the total is 24. The flag `-r 5` outranks the variable (total 21): the order in the expression sets the priority.
- Both flags and values from `.env` arrive as strings, so the rate is converted to a number with `Number(...)`. Without it `"20" / 100` would work by accident while `"20" + 1` would give `"201"`.
- `npm run -s total -- 100 --rate 8` runs a script from `package.json`; everything after `--` is passed to the script itself, `-s` removes npm's service lines. The unknown flag `--bogus` is rejected by `parseArgs` with a clear error `ERR_PARSE_ARGS_UNKNOWN_OPTION` (the process exits with code 1).
- `require('./price.js')` from CommonJS code in Node.js 24 loads the ES module synchronously and returns `[ 'withTax' ]` if the module has no top-level `await`. This differs from the error `require is not defined`, which occurs when `require` is called inside an ES module itself.
- The test lies in `tests/` and is named `*.test.js`, so `node --test` finds it itself. It also checks rounding to cents: `19.99` with 7.5% tax equals `21.49`.

## When to use what

| Task | Solution | Why |
|---|---|---|
| quickly check an expression | `node -p "..."` or the REPL | no file |
| a one-off script | `node file.js` | no setup |
| a project with commands | `package.json` and `npm run` | one entry point |
| settings without editing code | `--env-file` and `process.env` | values outside code |
| checking a function | `node --test` | built in, no dependencies |
| complex argument parsing | `parseArgs` or a library | validation and help |

Comparison: Node.js is not the only environment. Deno and Bun run the same language and include tests and a package manager, while the browser runs code without a file system and without `process`. For Python the similar set is an interpreter, `pyproject.toml` and `uv` ([Python](../../../python/overview.en.md)), for C# `dotnet` and a project file. The main difference of JavaScript: one language works in the browser and on the server, and the set of "built-in" APIs depends on the environment.

## Try it yourself

1. Run `node cli.js 10 --rate 20 5` and explain which value `rate` will get.
2. Remove `Number(...)` around `values.rate ?? ...` and add `+ 1` to the rate. What is printed for `--rate 5`?
3. Replace `"type": "module"` with `"commonjs"`. What happens to `import` in `cli.js`?

<details>
<summary>Answers</summary>

1. The arguments `10` and `5` are positional, `--rate 20` is a flag: `rate` equals `20`, the sum of prices is 15, the total is 18. `parseArgs` separates flags from positional arguments regardless of order.
2. The rate becomes the string `"5"` and `"5" + 1` equals `"51"`: plus with a string concatenates rather than adds. Conversion to a number is needed right at reading.
3. The `.js` file is read as CommonJS, and `import` in it causes `SyntaxError: Cannot use import statement outside a module`. Either restore `type: module` or rename the file to `.mjs`.

</details>

## Beginner mistakes

- ❌ Writing `require` in a project with `"type": "module"` → ✅ use `import` or a `.cjs` file.
- ❌ Expecting `window` or `document` in Node.js → ✅ those are browser objects.
- ❌ Forgetting the extension in an import (`'./lib'`) → ✅ ESM needs `'./lib.js'` (more in the [advanced theory](advanced.en.md#importing-files-and-json)).
- ❌ Taking `process.argv[0]` for the user's first argument → ✅ the user's arguments start at index 2.
- ❌ Committing `.env` → ✅ add it to `.gitignore`.

## Summary

- Node.js runs code in three ways: `node -p/-e`, a file, the REPL.
- `package.json` describes the project: `scripts`, `type`, dependencies; `npm run` and `node --run` run scripts.
- ES modules need `import`/`export` and extensions in paths, and `require` is unavailable; CommonJS can be used through `.cjs`.
- Arguments (`process.argv`, `parseArgs`) and environment variables (`--env-file`) arrive as strings.
- The built-in runner `node --test` checks functions without third-party packages.

**Next:** in the scenario the string `"5" + 1` gave `"51"` while `20 / 100` gave a number. What value types are in JavaScript and when they are converted to each other is explained by [module 02](../02-types-and-values/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — ESM versus CommonJS, imports, exit codes
- Next module: [02 · Types and values](../02-types-and-values/overview.en.md)
- Comparison: [Python and uv](../../../python/overview.en.md) — a similar set of tools

## Sources

- [Node.js: Command-line API](https://nodejs.org/docs/latest-v24.x/api/cli.html)
- [Node.js: Modules: ECMAScript modules](https://nodejs.org/docs/latest-v24.x/api/esm.html)
- [Node.js: Test runner](https://nodejs.org/docs/latest-v24.x/api/test.html)
- [Node.js: Process (`process.argv`)](https://nodejs.org/docs/latest-v24.x/api/process.html#processargv)
- [npm: package.json](https://docs.npmjs.com/cli/v11/configuring-npm/package-json)
