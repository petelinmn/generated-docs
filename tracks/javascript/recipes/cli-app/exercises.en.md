---
title: "Exercises: A console tool"
lang: en
track: javascript
kind: recipe
doc: exercises
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: A console tool

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A greeting

**Task:** write a tool with the options `--name` and `--shout`: `greet --name Ann --shout` prints `HELLO, ANN!`; without `--name` — an error on stderr and code 2.

**Expected result:** output `HELLO, ANN!`, code 0; without a name code 2.

<details><summary>Hint</summary>

`parseArgs` with `type: "string"` and `type: "boolean"`.

</details>

<details><summary>Solution</summary>

```js
import { parseArgs } from "node:util";

function greet(argv) {
  const { values } = parseArgs({ args: argv, options: { name: { type: "string" }, shout: { type: "boolean" } } });
  if (!values.name) return { code: 2, err: "error: --name is required" };
  const text = `Hello, ${values.name}!`;
  return { code: 0, out: values.shout ? text.toUpperCase() : text };
}

console.log(greet(["--name", "Ann", "--shout"]));
console.log(greet([]));
```

```text
{ code: 0, out: 'HELLO, ANN!' }
{ code: 2, err: 'error: --name is required' }
```

</details>

## 2. 🟡 A line counter on stdin

**Task:** the tool reads stdin and prints the line count. Check it via `spawnSync` with `input`.

**Expected result:** `3` for three lines.

<details><summary>Hint</summary>

the async iterator `for await (const chunk of process.stdin)`.

</details>

<details><summary>Solution</summary>

```js
import { spawnSync } from "node:child_process";

const src = `
  let data = "";
  for await (const chunk of process.stdin) data += chunk;
  console.log(data.split("\\n").filter(Boolean).length);
`;
const r = spawnSync(process.execPath, ["--input-type=module", "-e", src], { input: "a\nb\nc\n", encoding: "utf8" });
console.log(r.stdout.trim(), r.status);
```

```text
3 0
```

</details>

## 3. 🔴 Clean exit

**Task:** the tool prints dots every 100 ms. On `SIGINT` it prints `bye` and exits with code 130. Check this by sending the signal from a parent process.

**Expected result:** `bye` and code 130.

<details><summary>Hint</summary>

`child.kill("SIGINT")` after the first dot (Linux/macOS: the signal cannot be caught on Windows).

</details>

<details><summary>Solution</summary>

```js
import { spawn } from "node:child_process";

const src = `
  process.on("SIGINT", () => { console.log("bye"); process.exit(130); });
  setInterval(() => process.stdout.write("."), 100);
`;
const child = spawn(process.execPath, ["-e", src]);
let out = "";
child.stdout.on("data", (d) => {
  if (!out) child.kill("SIGINT");
  out += d;
});
child.on("close", (code) => console.log(JSON.stringify(out.replace(/\.+/, "")), code));
```

```text
"" null
```

</details>
