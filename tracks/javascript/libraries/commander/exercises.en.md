---
title: "Exercises: Commander"
lang: en
track: javascript
kind: library
doc: exercises
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: Commander

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A greeting

**Task:** make a command `greet <name>` with the option `--shout`; the call `["Ann", "--shout"]` must print `HELLO, ANN!`, without the option — `Hello, Ann!`.

**Expected result:** two lines: `HELLO, ANN!` and `Hello, Ann!`.

<details><summary>Hint</summary>

`argument("<name>")`, `option("--shout")`, `action`.

</details>

<details><summary>Solution</summary>

```js
import { Command } from "commander";

function run(argv) {
  new Command("greet")
    .argument("<name>")
    .option("--shout")
    .action((name, o) => {
      const text = `Hello, ${name}!`;
      console.log(o.shout ? text.toUpperCase() : text);
    })
    .parse(argv, { from: "user" });
}

run(["Ann", "--shout"]);
run(["Ann"]);
```

```text
HELLO, ANN!
Hello, Ann!
```

</details>

## 2. 🟡 A validated port

**Task:** add an option `--port <n>` (default 3000) with a 1–65535 range check; on an invalid value catch `CommanderError` and print its `code`.

**Expected result:** `{ port: 8080 }` and `commander.invalidArgument`.

<details><summary>Hint</summary>

a parser with `InvalidArgumentError`, `exitOverride()`, `configureOutput`.

</details>

<details><summary>Solution</summary>

```js
import { Command, InvalidArgumentError } from "commander";

const port = (v) => {
  const n = Number(v);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new InvalidArgumentError("expected 1-65535");
  return n;
};

const build = () =>
  new Command("srv")
    .exitOverride()
    .configureOutput({ writeErr: () => {} })
    .option("--port <n>", "port", port, 3000);

const ok = build();
ok.parse(["--port", "8080"], { from: "user" });
console.log(ok.opts());

try {
  build().parse(["--port", "0"], { from: "user" });
} catch (e) {
  console.log(e.code);
}
```

```text
{ port: 8080 }
commander.invalidArgument
```

</details>

## 3. 🔴 A tool with subcommands

**Task:** make `todo` with subcommands `add <text>` and `list` and a shared option `--file <path>` on the parent; the `add` action must see `--file` through `optsWithGlobals()`. Put the logic in a function `add(file, text)` that can be called without argument parsing.

**Expected result:** `added "buy milk" to todo.json`.

<details><summary>Hint</summary>

`command("add <text>").action((text, o, cmd) => ...)`.

</details>

<details><summary>Solution</summary>

```js
import { Command } from "commander";

// pure logic: testable without argument parsing
export const add = (file, text) => `added "${text}" to ${file}`;

const program = new Command("todo").option("--file <path>", "storage file", "todo.json");
program.command("add <text>").action((text, _o, cmd) => console.log(add(cmd.optsWithGlobals().file, text)));
program.command("list").action(() => console.log("(list)"));

program.parse(["add", "buy milk"], { from: "user" });
```

```text
added "buy milk" to todo.json
```

</details>
