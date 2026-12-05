---
title: "Упражнения: программирование на уровне типов"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: программирование на уровне типов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Last

**Задача:** напишите `Last<T>` — тип последнего элемента кортежа — и проверьте `Last<[1, 2, 3]>` как `3`.

**Ожидаемый результат:** проверка проходит.

<details><summary>Подсказка</summary>

`T extends readonly [...unknown[], infer L]`.

</details>

<details><summary>Решение</summary>

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type Last<T extends readonly unknown[]> = T extends readonly [...unknown[], infer L] ? L : never;
type _1 = Expect<Equal<Last<[1, 2, 3]>, 3>>;
console.log("ok");
```

```text
ok
```

</details>

## 2. 🟡 CamelCase

**Задача:** напишите `CamelCase<S>` для `snake_case` и проверьте `"user_first_name"`.

**Ожидаемый результат:** проверка проходит.

<details><summary>Подсказка</summary>

рекурсия по `${infer H}_${infer R}` и `Capitalize`.

</details>

<details><summary>Решение</summary>

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type CamelCase<S extends string> =
  S extends `${infer H}_${infer R}` ? `${H}${Capitalize<CamelCase<R>>}` : S;
type _1 = Expect<Equal<CamelCase<"user_first_name">, "userFirstName">>;
console.log("ok");
```

```text
ok
```

</details>

## 3. 🔴 Типизированный get

**Задача:** реализуйте `get(obj, "a.b")` с автодополнением путей и точным типом результата.

**Ожидаемый результат:** `5432`.

<details><summary>Подсказка</summary>

`Paths<T>` для параметра и `Get<T, P>` для результата.

</details>

<details><summary>Решение</summary>

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}

const cfg = { db: { host: "h", port: 5432 }, name: "n" };
const port = get(cfg, "db.port");
type _1 = Expect<Equal<typeof port, number>>;
console.log(port);
```

```text
5432
```

</details>
