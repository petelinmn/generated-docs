---
title: "Типы для асинхронного кода: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типы для асинхронного кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Проверено: TypeScript 7.0.2, Node.js 24.15.

## Типы комбинаторов

`Promise.race` возвращает объединение типов результатов, `Promise.any` — тоже; первый промис с ошибкой для `any` не важен:

```ts
const slow = new Promise<string>((r) => setTimeout(r, 20, "slow"));
const fast = new Promise<number>((r) => setTimeout(r, 1, 7));

const winner = await Promise.race([slow, fast]);
const w: never = winner;
```

```text
snippet.ts(5,7): error TS2322: Type 'string | number' is not assignable to type 'never'.
  Type 'string' is not assignable to type 'never'.
```

```ts
const slow = new Promise<string>((r) => setTimeout(r, 20, "slow"));
const fast = new Promise<number>((r) => setTimeout(r, 1, 7));
const bad = () => Promise.reject(new Error("x"));

console.log(await Promise.race([slow, fast]));
console.log(await Promise.any([bad(), slow]));
try {
  await Promise.any([bad()]);
} catch (e) {
  console.log(e instanceof AggregateError, (e as AggregateError).errors.length);
}
```

```text
7
slow
true 1
```

`Promise.any` при полном провале бросает `AggregateError` с массивом `errors`.

## allSettled и сужение

`Promise.allSettled` возвращает `PromiseSettledResult<T>` — объединение с общим полем `status`. Это размеченное объединение, оно сужается проверкой `status`:

```ts
const results = await Promise.allSettled([
  Promise.resolve(1),
  Promise.reject(new Error("no")),
  Promise.resolve(3),
]);

for (const r of results) {
  if (r.status === "fulfilled") console.log("ok", r.value);   // narrowed to PromiseFulfilledResult<number>
  else console.log("fail", (r.reason as Error).message);       // narrowed to PromiseRejectedResult
}
```

```text
ok 1
fail no
ok 3
```

У отклонённого результата `reason` имеет тип `any`: сужайте его сами.

## Обобщённые асинхронные функции

Параметр типа проходит через `Promise<T>`: функция сохраняет тип результата того, что ей передали.

```ts
async function retry<T>(fn: () => Promise<T>, times: number): Promise<T> {
  let lastError: unknown;
  for (let i = 0; i < times; i++) {
    try {
      return await fn();            // await keeps the error inside this try/catch
    } catch (e) {
      lastError = e;
    }
  }
  throw lastError;
}

let calls = 0;
const value = await retry(async () => {
  calls++;
  if (calls < 3) throw new Error("flaky");
  return { ok: true, calls };
}, 5);
console.log(value);
const v: never = value;
```

```text
snippet.ts(20,7): error TS2322: Type '{ ok: boolean; calls: number; }' is not assignable to type 'never'.
```

```ts
async function retry<T>(fn: () => Promise<T>, times: number): Promise<T> {
  let lastError: unknown;
  for (let i = 0; i < times; i++) {
    try {
      return await fn();            // await keeps the error inside this try/catch
    } catch (e) {
      lastError = e;
    }
  }
  throw lastError;
}

let calls = 0;
const value = await retry(async () => {
  calls++;
  if (calls < 3) throw new Error("flaky");
  return { ok: true, calls };
}, 5);
console.log(value);
```

```text
{ ok: true, calls: 3 }
```

`return await fn()` внутри `try` нужен, чтобы ошибка попала в `catch` этой функции; тип при этом тот же.

## Awaited и вывод типа результата

`Awaited<T>` — рекурсивная распаковка. С ним удобно описывать «результат любой async-функции»:

```ts
type A = Awaited<Promise<string>>;
type B = Awaited<Promise<Promise<number>>>;      // unwrapped recursively
type D = Awaited<{ then(onfulfilled: (v: bigint) => void): void }>;   // a thenable

const a: never = "" as unknown as A;
const b: never = 0 as unknown as B;
const d: never = 0n as unknown as D;
```

```text
snippet.ts(5,7): error TS2322: Type 'string' is not assignable to type 'never'.
snippet.ts(6,7): error TS2322: Type 'number' is not assignable to type 'never'.
snippet.ts(7,7): error TS2322: Type 'bigint' is not assignable to type 'never'.
```

```ts
async function load() {
  if (Math.random() > 2) return "text";
  return 42;
}
const p = load();
const x: never = p;

type Result = Awaited<ReturnType<typeof load>>;
const y: never = null as unknown as Result;
```

```text
snippet.ts(6,7): error TS2322: Type 'Promise<"text" | 42>' is not assignable to type 'never'.
snippet.ts(9,7): error TS2322: Type '"text" | 42' is not assignable to type 'never'.
  Type '"text"' is not assignable to type 'never'.
```

`Awaited<ReturnType<typeof f>>` — идиома «тип значения, которое вернёт `f` после `await`». Подробнее о служебных типах — в модуле [09 · Служебные типы](../09-utility-types/overview.ru.md).

## Плавающие промисы

Компилятор не проверяет, что промис кто-то ждёт или обрабатывает:

```ts
const log = async (m: string): Promise<void> => { console.log(m); };

[1, 2].forEach(async (n) => {          // compiles: a callback returning Promise fits a void callback
  await Promise.resolve();
  await log(`n=${n}`);
});
console.log("after forEach");
await new Promise((r) => setTimeout(r, 5));
```

```text
after forEach
n=1
n=2
```

Колбэк `async (n) => ...` возвращает `Promise<void>`, а `forEach` ждёт колбэк, возвращающий `void`; такая подстановка разрешена, поэтому `"after forEach"` печатается раньше `n=1`. Для поиска таких ошибок используют правила линтера `no-floating-promises` и `no-misused-promises` ([typescript-eslint](https://typescript-eslint.io/rules/no-floating-promises/)); см. [21 · TypeScript в продакшене](../21-typescript-in-production/overview.ru.md).

## Асинхронные итераторы и генераторы

Тип `AsyncGenerator<T, TReturn, TNext>`: `T` — выдаваемые значения, `TReturn` — результат `return`, `TNext` — тип аргумента `next()`.

```ts
async function* countTo(n: number): AsyncGenerator<number, string, undefined> {
  for (let i = 1; i <= n; i++) {
    await new Promise((r) => setTimeout(r, 1));
    yield i;
  }
  return "done";
}

for await (const i of countTo(3)) {
  console.log(i);                       // i: number
}

const it = countTo(1);
console.log(await it.next(), await it.next(), await it.next());
```

```text
1
2
3
{ value: 1, done: false } { value: 'done', done: true } { value: undefined, done: true }
```

Интерфейс `AsyncIterable<T>` реализуется методом `[Symbol.asyncIterator]()`:

```ts
class Ticker implements AsyncIterable<number> {
  constructor(private readonly limit: number) {}

  [Symbol.asyncIterator](): AsyncIterator<number> {
    let i = 0;
    const limit = this.limit;
    return {
      async next(): Promise<IteratorResult<number>> {
        return i < limit ? { value: i++, done: false } : { value: undefined, done: true };
      },
    };
  }
}

const seen: number[] = [];
for await (const t of new Ticker(3)) seen.push(t);
console.log(seen);
```

```text
[ 0, 1, 2 ]
```

`for...of` по асинхронному итератору — ошибка (и наоборот, `for await` принимает и обычный итерируемый объект):

```ts
const nums = [1, 2, 3];
for await (const n of nums) {
  console.log(n);            // allowed: for await also accepts a sync iterable
}
for (const n of (async function* () { yield 1; })()) {
  console.log(n);
}
```

```text
snippet.ts(5,17): error TS2488: Type 'AsyncGenerator<number, void, unknown>' must have a '[Symbol.iterator]()' method that returns an iterator.
```

## Promise.withResolvers, Promise.try и AbortSignal

`Promise.withResolvers<T>()` возвращает `{ promise, resolve, reject }`; `Promise.try(fn)` превращает синхронное исключение в отклонённый промис. В типах они доступны при подключении `lib` `es2024` и `es2025`/`esnext` соответственно (в проверке использовано `"lib": ["esnext"]`).

```ts
const { promise, resolve, reject } = Promise.withResolvers<number>();
setTimeout(() => resolve(42), 1);
console.log(await promise);
const r: typeof reject = reject;
console.log(typeof r);
```

```text
42
function
```

```ts
const r = await Promise.try(() => JSON.parse('{"a":1}'));
console.log(r);
const rejected = Promise.try(() => { throw new Error("sync throw"); });
console.log(await rejected.catch((e: Error) => e.message));
```

```text
{ a: 1 }
sync throw
```

Отмену описывают `AbortSignal` (тип из `lib`/`@types/node`); причина отмены — `signal.reason` с типом `any`:

```ts
async function fetchLike(signal: AbortSignal): Promise<string> {
  return new Promise((resolve, reject) => {
    const t = setTimeout(() => resolve("done"), 50);
    signal.addEventListener("abort", () => {
      clearTimeout(t);
      reject(signal.reason);
    }, { once: true });
  });
}

try {
  await fetchLike(AbortSignal.timeout(5));
} catch (e) {
  console.log(e instanceof DOMException, (e as DOMException).name);
}
```

```text
true TimeoutError
```

## Лучшие практики

- Аннотируйте возвращаемый тип публичных `async`-функций явно: `Promise<User>` читается лучше, чем вывод.
- Всегда задавайте `<T>` у `new Promise`.
- Типизируйте ошибки как `unknown` и сужайте; не пишите `catch (e: any)`.
- Включите линтер для плавающих промисов.
- Для результата `allSettled` сужайте по `status`, а не приводите типы.

## Частые ошибки

- `forEach(async ...)` вместо `for...of` с `await` или `Promise.all(items.map(...))`.
- Ожидание, что `Promise.race` отменит проигравших: типы тут не помогут, нужен `AbortSignal`.
- Использование `Promise<Promise<T>>`: вложенных промисов не бывает, см. [экспертную теорию](expert.ru.md#подвохи).

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md), [10 · Условные типы и infer](../10-conditional-types/overview.ru.md)
- [JavaScript: промисы и async/await, продвинутый уровень](../../../javascript/modules/12-promises-and-async-await/advanced.ru.md)

## Источники

- [TypeScript: lib.es2015.promise.d.ts](https://github.com/microsoft/TypeScript/blob/main/src/lib/es2015.promise.d.ts)
- [TypeScript 4.5: Awaited](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
- [TypeScript 2.3: async iteration](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-2-3.html#generators-and-iteration-for-es5es3)
- [typescript-eslint: no-floating-promises](https://typescript-eslint.io/rules/no-floating-promises/)
