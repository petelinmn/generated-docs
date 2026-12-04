---
title: "Упражнения: Конфигурация из окружения"
lang: ru
track: javascript
kind: recipe
doc: exercises
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Упражнения: Конфигурация из окружения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Безопасный порт

**Задача:** напишите `readPort(env)`: по умолчанию `3000`; если значение не целое число от 1 до 65535 — бросьте ошибку `invalid PORT`. Проверьте `{}`, `{ PORT: "8080" }`, `{ PORT: "oops" }`.

**Ожидаемый результат:** `3000`, `8080`, `invalid PORT`.

<details><summary>Подсказка</summary>

`Number`, `Number.isInteger`, `??`.

</details>

<details><summary>Решение</summary>

```js
function readPort(env) {
  const n = Number(env.PORT ?? 3000);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new Error("invalid PORT");
  return n;
}

console.log(readPort({}), readPort({ PORT: "8080" }));
try {
  readPort({ PORT: "oops" });
} catch (e) {
  console.log(e.message);
}
```

```text
3000 8080
invalid PORT
```

</details>

## 2. 🟡 Конфигурация со схемой

**Задача:** опишите схему zod для `{ HOST (по умолчанию localhost), PORT (число), DEBUG (stringbool), TOKEN (≥8 символов) }` и покажите успешный разбор и список ошибок для `{ PORT: "x", TOKEN: "abc" }`.

**Ожидаемый результат:** `{ host: 'localhost', port: 80, debug: true, token: 'abcdefgh' }` и два сообщения об ошибках.

<details><summary>Подсказка</summary>

`z.coerce.number()`, `z.stringbool()`, `safeParse`, `error.issues`.

</details>

<details><summary>Решение</summary>

```js
import { z } from "zod";

const Env = z.object({
  HOST: z.string().default("localhost"),
  PORT: z.coerce.number().int(),
  DEBUG: z.stringbool().default(false),
  TOKEN: z.string().min(8),
});

const ok = Env.parse({ PORT: "80", DEBUG: "true", TOKEN: "abcdefgh" });
console.log({ host: ok.HOST, port: ok.PORT, debug: ok.DEBUG, token: ok.TOKEN });

const bad = Env.safeParse({ PORT: "x", TOKEN: "abc" });
console.log(bad.error.issues.map((i) => `${i.path[0]}: ${i.code}`));
```

```text
{ host: 'localhost', port: 80, debug: true, token: 'abcdefgh' }
[ 'PORT: invalid_type', 'TOKEN: too_small' ]
```

</details>

## 3. 🔴 Слои и маскирование

**Задача:** объедините умолчания `{ port: 3000, db: { host: "localhost", password: "" } }`, «файл» `{ db: { host: "db.internal" } }` и окружение `{ db: { password: "s3cret-pass" } }`; выведите итог с замаскированным паролем и убедитесь, что исходный объект не изменён.

**Ожидаемый результат:** `{ port: 3000, db: { host: 'db.internal', password: 's3***ss' } }` и `true`.

<details><summary>Подсказка</summary>

глубокое слияние без мутации и функция `mask`.

</details>

<details><summary>Решение</summary>

```js
const isObj = (v) => v && typeof v === "object" && !Array.isArray(v);
const merge = (a, b) => {
  const out = { ...a };
  for (const [k, v] of Object.entries(b)) out[k] = isObj(v) && isObj(a[k]) ? merge(a[k], v) : v;
  return out;
};

const defaults = { port: 3000, db: { host: "localhost", password: "" } };
const cfg = [{ db: { host: "db.internal" } }, { db: { password: "s3cret-pass" } }].reduce(merge, defaults);

const mask = (s) => s.slice(0, 2) + "***" + s.slice(-2);
console.log({ ...cfg, db: { ...cfg.db, password: mask(cfg.db.password) } });
console.log(defaults.db.password === "");
```

```text
{ port: 3000, db: { host: 'db.internal', password: 's3***ss' } }
true
```

</details>
