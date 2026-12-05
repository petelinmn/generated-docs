---
title: "Типы для асинхронного кода: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типы для асинхронного кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Проверено: TypeScript 7.0.2, Node.js 24.15. Определения типов процитированы из `lib` TypeScript 7.0.2.

## Справочник

| Тип или конструкция | Назначение |
|---|---|
| `Promise<T>` | значение типа `T` в будущем; результат любой `async`-функции |
| `PromiseLike<T>` | минимальный интерфейс «thenable» с методом `then` |
| `Awaited<T>` | тип результата `await T`; рекурсивно снимает `Promise` и thenable |
| `PromiseSettledResult<T>` | `PromiseFulfilledResult<T> \| PromiseRejectedResult` с полем `status` |
| `PromiseConstructor` | тип глобального `Promise`: `all`, `race`, `allSettled`, `any`, `resolve`, `reject`, `withResolvers`, `try` |
| `PromiseWithResolvers<T>` | `{ promise, resolve, reject }` из `Promise.withResolvers` |
| `AsyncIterable<T>` / `AsyncIterator<T>` | протокол асинхронной итерации (`Symbol.asyncIterator`, `next()`) |
| `AsyncIterableIterator<T>` | итератор, который одновременно итерируемый |
| `AsyncGenerator<T, TReturn, TNext>` | результат `async function*` |
| `ReturnType<typeof f>` | `Promise<...>` для async-функции; чтобы получить значение — `Awaited<ReturnType<...>>` |
| Опция `lib` | `es2015.promise`, `es2018.asynciterable`, `es2018.asyncgenerator`, `es2020.promise` (allSettled), `es2021.promise` (any), `es2024.promise` (withResolvers), `es2025.promise` (try) |
| Опция `target` | уровень вывода: до `es2017` `async`/`await` понижаются до генераторов или конечных автоматов |
| `useUnknownInCatchVariables` | входит в `strict`: `catch (e)` даёт `unknown` |
| `strictNullChecks` | влияет на `Awaited<null \| undefined>` и `Promise<T \| undefined>` |

Сигнатуры из `lib` (TypeScript 7.0.2):

| Метод | Сигнатура (сокращённо) |
|---|---|
| `Promise.all` | `all<T extends readonly unknown[] \| []>(values: T): Promise<{ -readonly [P in keyof T]: Awaited<T[P]> }>` |
| `Promise.race` / `Promise.any` | `Promise<Awaited<T[number]>>` |
| `Promise.allSettled` | `Promise<{ -readonly [P in keyof T]: PromiseSettledResult<Awaited<T[P]>> }>` |
| `Promise.try` | `try<T, U extends unknown[]>(callbackFn: (...args: U) => T \| PromiseLike<T>, ...args: U): Promise<Awaited<T>>` |
| `Promise.withResolvers` | `withResolvers<T>(): PromiseWithResolvers<T>` |

## Внутреннее устройство

**Как компилятор типизирует `await`.** Выражение `await e` имеет тип `Awaited<typeof e>`. Определение в `lib.es5.d.ts`:

```ts
type Awaited<T> = T extends null | undefined ? T :
    T extends object & { then(onfulfilled: infer F, ...args: infer _): any } ?
        F extends ((value: infer V, ...args: infer _) => any) ?
            Awaited<V> :
        never :
    T;
```

Это условный тип с `infer`: он берёт первый параметр колбэка `then` и рекурсивно распаковывает его. Поэтому `Awaited<Promise<Promise<number>>>` — `number`, а объект с методом `then` распаковывается так же, как настоящий промис.

**Почему `Promise.all` возвращает кортеж.** Параметр объявлен как `T extends readonly unknown[] | []`. Часть `| []` — подсказка компилятору выводить кортеж, а не массив; результат — отображаемый тип `{ -readonly [P in keyof T]: Awaited<T[P]> }`, который поэлементно применяет `Awaited` и снимает `readonly`. В версии 7.0.2 перегрузка для произвольного `Iterable` в `lib.es2015.promise.d.ts` закомментирована: передать `Set<Promise<number>>` напрямую нельзя, сначала `[...set]`.

**Тип `async`-функции.** Компилятор требует, чтобы аннотированный результат был глобальным `Promise<T>` (ошибка `TS1064`). Выведенный тип — `Promise<` объединение типов всех `return` `>`. `return` с промисом не создаёт вложенности: тип возвращаемого выражения распаковывается.

**Понижение уровня.** При `target` ниже `es2017` компилятор переписывает `async`/`await` в генераторы (для `es2015`/`es2016`) или в конечные автоматы. При `target: es2023` и выше `async` остаётся в выводе как есть. Типы стираются, на рантайм не влияют.

**`for await`.** Требует `Symbol.asyncIterator` или обычный итерируемый объект (элементы тогда распаковываются через `Awaited`). Подключается через `lib` `es2018.asynciterable`.

## Подвохи

### 1. Колбэк с промисом подходит для колбэка с void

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

Тип `() => Promise<void>` присваивается типу `() => void`: возвращаемое значение игнорируется. Компилятор не видит ошибки; `"after forEach"` печатается раньше, чем завершатся колбэки.

### 2. Thenable ждётся, но не является PromiseLike

```ts
const thenable = {
  then(onFulfilled: (value: number) => void) {
    onFulfilled(7);
  },
};

const n = await thenable;       // await accepts any thenable
console.log(n + 1);
console.log(Promise.resolve(thenable) instanceof Promise);
```

```text
8
true
```

```ts
const thenable = {
  then(onFulfilled: (value: number) => void) {
    onFulfilled(7);
  },
};
const p: PromiseLike<number> = thenable;   // await accepts it, but the type does not match PromiseLike
```

```text
snippet.ts(6,7): error TS2322: Type '{ then(onFulfilled: (value: number) => void): void; }' is not assignable to type 'PromiseLike<number>'.
  Types of property 'then' are incompatible.
    Type '(onFulfilled: (value: number) => void) => void' is not assignable to type '<TResult1 = number, TResult2 = never>(onfulfilled?: ((value: number) => TResult1 | PromiseLike<TResult1>) | null | undefined, onrejected?: ((reason: any) => TResult2 | PromiseLike<...>) | null | undefined) => PromiseLike<...>'.
      Types of parameters 'onFulfilled' and 'onfulfilled' are incompatible.
        Type '((value: number) => TResult1 | PromiseLike<TResult1>) | null | undefined' is not assignable to type '(value: number) => void'.
          Type 'undefined' is not assignable to type '(value: number) => void'.
```

`await` принимает любой объект с методом `then`, но тип `PromiseLike<T>` требует полной сигнатуры `then` (с `onrejected` и результатом `PromiseLike`).

### 3. Вложенного промиса не существует

```ts
async function f(): Promise<number> {
  return Promise.resolve(1);       // returning a Promise<number> from async: still Promise<number>, not Promise<Promise<number>>
}
const p: Promise<Promise<number>> = f();
```

```text
snippet.ts(4,7): error TS2322: Type 'Promise<number>' is not assignable to type 'Promise<Promise<number>>'.
  Type 'number' is not assignable to type 'Promise<number>'.
```

Рантайм не создаёт `Promise<Promise<number>>`: возврат промиса из `async` его «плющит». Тип отражает это.

### 4. await ненужного значения не ошибка

```ts
const n = await 5;
console.log(n);
```

```text
5
```

`tsc` ничего не сообщает про `await 5` (в редакторе появляется только подсказка 80007 «`await` has no effect»). Значение просто оборачивается в промис.

### 5. Тип результата — объединение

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

Если ветки возвращают разные типы, результат — `Promise<"text" | 42>`; литералы сохраняются (`"text"`, `42`), а не расширяются, потому что это возвращаемое значение функции без аннотации.

### 6. `Promise<never>` исчезает из объединения

```ts
const fail = (): Promise<never> => Promise.reject(new Error("x"));
const value: number = await Promise.race([fail(), Promise.resolve(1)]);
console.log(value);
const f = async () => { throw new Error("y"); };
const g: never = f;
```

```text
snippet.ts(5,7): error TS2322: Type '() => Promise<never>' is not assignable to type 'never'.
```

`Promise<never>` не вносит вклад в результат `race`: тип `value` — `number`. Ошибка только в последней строке (проверка `never` для `f`).

### 7. new Promise без аргумента типа

```ts
function delay<T>(ms: number, value: T): Promise<T> {
  return new Promise<T>((resolve) => setTimeout(() => resolve(value), ms));
}

console.log(await delay(5, "ok"));

const lost = new Promise((resolve) => resolve(1));   // without <T> it is Promise<unknown>
const n: number = await lost;
```

```text
snippet.ts(8,7): error TS2322: Type 'unknown' is not assignable to type 'number'.
```

### 8. for-of по асинхронному итератору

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

### 9. catch и unknown

```ts
async function fail(): Promise<never> {
  throw new Error("boom");
}

try {
  await fail();
} catch (e) {                     // strict: e is unknown, not any
  if (e instanceof Error) console.log("Error:", e.message);
  else console.log("not an Error:", e);
}

try {
  await fail();
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(15,15): error TS18046: 'e' is of type 'unknown'.
```

## Компромиссы и альтернативы

- **Явные аннотации против вывода.** Для публичных функций явный `Promise<T>` защищает контракт; для локальных достаточно вывода.
- **`Promise.all` против `allSettled`.** `all` быстро падает при первой ошибке; `allSettled` даёт полную картину ценой ручного сужения.
- **Результат как значение (`Result<T, E>`).** Вместо исключений часть кода возвращает `{ ok: true, value } | { ok: false, error }`: ошибки становятся частью типа (см. [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)). Цена — «заражение» сигнатур.
- **Библиотеки.** Для отмены и конкурентности применяют `AbortSignal`, `p-limit`, Effect; типы у них свои.
- **Линтер вместо компилятора.** Плавающие промисы ловит только `typescript-eslint`.

## Вопросы с собеседований

<details><summary>1. Какой тип у результата `async`-функции?</summary>

`Promise<T>`, где `T` — тип возвращаемого значения; аннотация `: T` без `Promise` — ошибка `TS1064`.

→ [основы](basics.ru.md#async-функции-и-promise)

</details>

<details><summary>2. Что делает `Awaited<T>`?</summary>

Рекурсивно снимает `Promise` и thenable, описывая тип результата `await`; `Awaited<Promise<Promise<number>>>` — `number`.

→ [внутреннее устройство](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>3. Почему `Promise.all([a, b])` возвращает кортеж, а не массив?</summary>

Параметр объявлен как `T extends readonly unknown[] | []`: часть `| []` заставляет вывод давать кортеж; результат — отображаемый тип с `Awaited` для каждой позиции.

→ [внутреннее устройство](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>4. Какой тип у `e` в `catch`?</summary>

`unknown` в режиме `strict` (`useUnknownInCatchVariables`): сначала сужение (`instanceof Error`), потом использование.

→ [основы](basics.ru.md#ошибки-в-catch)

</details>

<details><summary>5. Какой тип у `new Promise(...)` без аргумента типа?</summary>

`Promise<unknown>`: результат придётся приводить; пишите `new Promise<T>(...)`.

→ [основы](basics.ru.md#создание-промиса-new-promise)

</details>

<details><summary>6. Почему `forEach(async ...)` компилируется, хотя не ждёт колбэки?</summary>

`() => Promise<void>` присваивается типу `() => void`: возвращаемое значение void-колбэка игнорируется. Ловит это только линтер (`no-misused-promises`).

→ [подвох 1](expert.ru.md#1-колбэк-с-промисом-подходит-для-колбэка-с-void)

</details>

<details><summary>7. Как сузить результат `Promise.allSettled`?</summary>

Проверкой поля `status`: `"fulfilled"` даёт `PromiseFulfilledResult<T>` с `value`, `"rejected"` — `PromiseRejectedResult` с `reason`.

→ [продвинутая теория](advanced.ru.md#allsettled-и-сужение)

</details>

<details><summary>8. Чем `Promise<void>` отличается от `void` в позиции колбэка?</summary>

`Promise<void>` — настоящий промис, который можно ждать; `void` в типе колбэка означает «результат не используется», поэтому ему можно присвоить функцию с любым результатом.

→ [подвох 1](expert.ru.md#1-колбэк-с-промисом-подходит-для-колбэка-с-void)

</details>

<details><summary>9. Можно ли присвоить thenable типу `PromiseLike<T>`?</summary>

Не всегда: `await` примет объект с `then(onFulfilled)`, но `PromiseLike<T>` требует полную сигнатуру `then` с необязательными `onfulfilled`/`onrejected` и результатом `PromiseLike`.

→ [подвох 2](expert.ru.md#2-thenable-ждётся-но-не-является-promiselike)

</details>

<details><summary>10. Что означают три параметра `AsyncGenerator<T, TReturn, TNext>`?</summary>

`T` — выдаваемые `yield` значения, `TReturn` — значение `return` (поле `value` при `done: true`), `TNext` — тип аргумента `next()`.

→ [продвинутая теория](advanced.ru.md#асинхронные-итераторы-и-генераторы)

</details>

<details><summary>11. Как получить тип значения, которое вернёт async-функция?</summary>

`Awaited<ReturnType<typeof f>>`: `ReturnType` даёт `Promise<...>`, `Awaited` снимает обёртку.

→ [продвинутая теория](advanced.ru.md#awaited-и-вывод-типа-результата)

</details>

<details><summary>12. Почему `Promise<Promise<number>>` практически не встречается?</summary>

Возврат промиса из `async` и `then` «плющит» результат: тип возвращаемого выражения распаковывается, и присвоить `Promise<number>` типу `Promise<Promise<number>>` нельзя.

→ [подвох 3](expert.ru.md#3-вложенного-промиса-не-существует)

</details>

<details><summary>13. Как поймать забытый `await` на уровне типов?</summary>

Частично: ошибки `TS2339` (свойство у `Promise`) и `TS2801` (условие всегда истинно). Остальное — только линтер (`no-floating-promises`).

→ [основы](basics.ru.md#забытый-await)

</details>

<details><summary>14. Можно ли использовать `for...of` для асинхронного генератора?</summary>

Нет, `TS2488`: нужен `for await...of`. Обратное разрешено: `for await` принимает и синхронный итерируемый объект.

→ [продвинутая теория](advanced.ru.md#асинхронные-итераторы-и-генераторы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Условные типы и infer](../10-conditional-types/overview.ru.md) (устройство `Awaited`)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/expert.ru.md)
- Аналоги: [Python: asyncio](../../../python/modules/14-asyncio/expert.ru.md), [C#: async/await](../../../csharp/modules/10-async-await/expert.ru.md)

## Источники

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript 4.5: Awaited](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
- [TypeScript: lib.es5.d.ts](https://github.com/microsoft/TypeScript/blob/main/src/lib/es5.d.ts)
- [TypeScript: lib.es2015.promise.d.ts](https://github.com/microsoft/TypeScript/blob/main/src/lib/es2015.promise.d.ts)
- [TSConfig: lib](https://www.typescriptlang.org/tsconfig/#lib)
