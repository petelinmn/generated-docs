---
title: "TypeScript в продакшене: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript в продакшене: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Директивы подавления

Для известных проблем есть две директивы. `@ts-ignore` подавляет любую ошибку в следующей строке, всегда. `@ts-expect-error` подавляет, но сам становится ошибкой, если подавлять нечего:

`src/d.ts`:

```ts
let n: number = 1;
// @ts-ignore
n = "x";
// @ts-expect-error
n = 2;
export { n };
```

```console
$ npx tsc -p .
src/d.ts(4,1): error TS2578: Unused '@ts-expect-error' directive.
```

Директива `@ts-expect-error` стоит предпочтения: когда проблему исправят, компилятор сообщит, что директиву нужно убрать. Рядом полезно писать причину.

## Данные на границе: unknown и проверка

Данные из JSON, сети и ввода пользователя не имеют проверенного типа. Тип `unknown` заставляет проверить значение до использования (подробнее — в [модуле 13](../13-errors-and-validation/overview.ru.md)):

```ts
interface User {
  id: number;
  name: string;
}

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && typeof (v as User).id === "number"
    && typeof (v as User).name === "string";
}

function parseUser(json: string): User {
  const data: unknown = JSON.parse(json);
  if (!isUser(data)) throw new TypeError("not a User");
  return data;
}

console.log(parseUser('{"id":1,"name":"Ann"}'));
try {
  parseUser('{"id":"1"}');
} catch (e) {
  console.log((e as Error).message);
}
```

```text
{ id: 1, name: 'Ann' }
not a User
```

## Проектирование типов API

### Объекты опций и литералы

Параметры лучше собирать в объект с необязательными полями: вызов читается, а лишние имена в литерале отвергаются.

```ts
interface Options {
  retries?: number;
  timeoutMs?: number;
}

export function connect(url: string, options: Options = {}): string {
  const { retries = 3, timeoutMs = 1000 } = options;
  return `${url} retries=${retries} timeout=${timeoutMs}`;
}

console.log(connect("db://x"));
console.log(connect("db://x", { retries: 5 }));
// @ts-expect-error unknown option names are rejected in an object literal
connect("db://x", { retry: 5 });
```

```text
db://x retries=3 timeout=1000
db://x retries=5 timeout=1000
```

### Объединения вместо флагов и исключений

Результат, который может быть ошибкой, выразим размеченным объединением: компилятор заставит проверить `ok`.

```ts
type Result<T> = { ok: true; value: T } | { ok: false; error: string };

function parseIntSafe(s: string): Result<number> {
  const n = Number.parseInt(s, 10);
  return Number.isNaN(n) ? { ok: false, error: `not a number: ${s}` } : { ok: true, value: n };
}

for (const s of ["42", "x"]) {
  const r = parseIntSafe(s);
  console.log(r.ok ? r.value : r.error);
}
```

```text
42
not a number: x
```

### Брендированные типы

Структурная типизация не отличает `string`-идентификатор пользователя от `string`-идентификатора заказа. «Бренд» делает их несовместимыми:

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

const userId = (s: string) => s as UserId;
const orderId = (s: string) => s as OrderId;

function loadUser(id: UserId): string {
  return `user:${id}`;
}

console.log(loadUser(userId("u1")));
// @ts-expect-error an OrderId is not a UserId
loadUser(orderId("o1"));
```

```text
user:u1
```

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

declare const o: OrderId;
declare function loadUser(id: UserId): string;
loadUser(o);
loadUser("u1");
```

```text
snippet.ts(7,10): error TS2345: Argument of type 'OrderId' is not assignable to parameter of type 'UserId'.
  Type 'OrderId' is not assignable to type '{ readonly __brand: "UserId"; }'.
    Types of property '__brand' are incompatible.
      Type '"OrderId"' is not assignable to type '"UserId"'.
snippet.ts(8,10): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

### Перегрузки или обобщения

Если результат зависит от типа аргумента, подойдёт обобщённая функция; перегрузки нужны, когда набор допустимых вызовов конечен и каждому соответствует свой результат:

```ts
function wrap(x: string): string[];
function wrap(x: number): number[];
function wrap(x: string | number): (string | number)[] {
  return [x];
}

const a = wrap("a");
const b = wrap(1);
console.log(a, b);
// @ts-expect-error no overload accepts boolean
wrap(true);
```

```text
[ 'a' ] [ 1 ]
```

```ts
function wrap<T>(x: T): T[] {
  return [x];
}

const a = wrap("a");
const b = wrap(1);
const c = wrap(true);
console.log(a, b, c);
```

```text
[ 'a' ] [ 1 ] [ true ]
```

### satisfies

Оператор `satisfies` проверяет значение на соответствие типу, не расширяя выведенный тип:

```ts
const routes = {
  home: "/",
  user: "/users/:id",
} satisfies Record<string, string>;

type Name = keyof typeof routes;
const n: Name = "home";
console.log(routes.user, n);
```

```text
/users/:id home
```

## Частые ошибки

- **`any` «на время»** — остаётся навсегда и отключает проверку вокруг себя.
- **`@ts-ignore` без причины** — прячет и будущие ошибки в той же строке.
- **Приведение `as` вместо проверки** — компилятор верит вам, а данные нет.
- **Включение всего `strict` одним коммитом** — тысячи ошибок, которые никто не читает.
- **Публичные типы, выведенные из реализации** — случайное изменение реализации меняет API.

## Линтинг

> ⚠️ Проверить: правила `typescript-eslint` (например, `no-explicit-any`, `no-floating-promises`) и их конфигурация в этих материалах не запускались; сверьтесь с документацией typescript-eslint.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [13 · Ошибки и валидация](../13-errors-and-validation/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)

## Источники

- [TypeScript: Type Checking JavaScript Files](https://www.typescriptlang.org/docs/handbook/type-checking-javascript-files.html)
- [TypeScript: Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [TypeScript: The satisfies operator](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html)
- [typescript-eslint: Getting Started](https://typescript-eslint.io/getting-started/)
