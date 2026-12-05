---
title: "Упражнения: ошибки и валидация"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Упражнения: ошибки и валидация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Нормализация ошибки

**Задача:** напишите `toError(e: unknown): Error` и примените в `catch` для брошенной строки.

**Ожидаемый результат:** `plain string`.

<details><summary>Подсказка</summary>

`instanceof Error`, иначе новая ошибка.

</details>

<details><summary>Решение</summary>

```ts
function toError(e: unknown): Error {
  return e instanceof Error ? e : new Error(String(e));
}
try {
  throw "plain string";
} catch (e) {
  console.log(toError(e).message);
}
```

```text
plain string
```

</details>

## 2. 🟡 Result

**Задача:** реализуйте `parsePort(s): Result<number, string>` и обработайте `"8080"` и `"x"`.

**Ожидаемый результат:** `port 8080` и `error bad port: x`.

<details><summary>Подсказка</summary>

дискриминант `ok`.

</details>

<details><summary>Решение</summary>

```ts
type Result<T, E> = { ok: true; value: T } | { ok: false; error: E };

function parsePort(s: string): Result<number, string> {
  const n = Number(s);
  return Number.isInteger(n) && n > 0 && n < 65536 ? { ok: true, value: n } : { ok: false, error: `bad port: ${s}` };
}

for (const s of ["8080", "x"]) {
  const r = parsePort(s);
  console.log(r.ok ? `port ${r.value}` : `error ${r.error}`);
}
```

```text
port 8080
error bad port: x
```

</details>

## 3. 🔴 Защитник и схема

**Задача:** проверьте `{ id: 1, name: "Ann" }` защитником типа и схемой Zod и убедитесь, что оба принимают данные.

**Ожидаемый результат:** `true true`.

<details><summary>Подсказка</summary>

`z.object(...).safeParse(...).success`.

</details>

<details><summary>Решение</summary>

```ts
import { z } from "zod";

interface User { id: number; name: string }
function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}
const User = z.object({ id: z.number(), name: z.string() });

const data: unknown = { id: 1, name: "Ann" };
console.log(isUser(data), User.safeParse(data).success);
```

```text
true true
```

</details>
