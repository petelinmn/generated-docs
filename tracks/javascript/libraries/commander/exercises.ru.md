---
title: "Упражнения: Commander"
lang: ru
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

# Упражнения: Commander

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Приветствие

**Задача:** сделайте команду `greet <name>` с опцией `--shout`; вызов `["Ann", "--shout"]` должен напечатать `HELLO, ANN!`, без опции — `Hello, Ann!`.

**Ожидаемый результат:** две строки: `HELLO, ANN!` и `Hello, Ann!`.

<details><summary>Подсказка</summary>

`argument("<name>")`, `option("--shout")`, `action`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Порт с проверкой

**Задача:** добавьте опцию `--port <n>` (по умолчанию 3000) с проверкой диапазона 1–65535; при неверном значении поймайте `CommanderError` и выведите его `code`.

**Ожидаемый результат:** `{ port: 8080 }` и `commander.invalidArgument`.

<details><summary>Подсказка</summary>

парсер с `InvalidArgumentError`, `exitOverride()`, `configureOutput`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Утилита с подкомандами

**Задача:** сделайте `todo` с подкомандами `add <text>` и `list`, общей опцией `--file <path>` у родителя; действие `add` должно видеть `--file` через `optsWithGlobals()`. Логику вынесите в функцию `add(file, text)`, которую можно вызвать без разбора аргументов.

**Ожидаемый результат:** `added "buy milk" to todo.json`.

<details><summary>Подсказка</summary>

`command("add <text>").action((text, o, cmd) => ...)`.

</details>

<details><summary>Решение</summary>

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
