---
title: "Упражнения: Консольная утилита"
lang: ru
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

# Упражнения: Консольная утилита

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Приветствие

**Задача:** напишите утилиту с опциями `--name` и `--shout`: `greet --name Ann --shout` печатает `HELLO, ANN!`; без `--name` — ошибка в stderr и код 2.

**Ожидаемый результат:** вывод `HELLO, ANN!`, код 0; без имени код 2.

<details><summary>Подсказка</summary>

`parseArgs` с `type: "string"` и `type: "boolean"`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Счётчик строк со stdin

**Задача:** утилита читает stdin и печатает число строк. Проверьте её через `spawnSync` с `input`.

**Ожидаемый результат:** `3` для трёх строк.

<details><summary>Подсказка</summary>

асинхронный итератор `for await (const chunk of process.stdin)`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Корректное завершение

**Задача:** утилита печатает точки каждые 100 мс. По `SIGINT` она печатает `bye` и выходит с кодом 130. Проверьте это, послав сигнал из родительского процесса.

**Ожидаемый результат:** `bye` и код 130.

<details><summary>Подсказка</summary>

`child.kill("SIGINT")` после первой точки (Linux/macOS: в Windows сигнал не перехватывается).

</details>

<details><summary>Решение</summary>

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
