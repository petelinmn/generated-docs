---
title: "Типы для асинхронного кода: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Типы для асинхронного кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Дженерики](../06-generics/overview.ru.md), [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/basics.ru.md) · Все примеры проверены: TypeScript 7.0.2 (`strict`, `module: nodenext`), Node.js 24.15, запуск через `tsx`.

Приём, который встретится ниже: присваивание `const x: never = значение` намеренно вызывает ошибку, и в её тексте компилятор показывает выведенный тип значения.

## О чём этот модуль

Почти любой реальный код ждёт чего-то снаружи: базу, сеть, файл. В JavaScript такое ожидание представлено промисом (promise) — объектом «результат придёт позже». Модуль показывает, как типизировать такие значения: `Promise<T>`, `async`-функции, `await`, параллельные запросы и ошибки в `catch`. Сквозной пример — оформление заказа: загрузка заказа, товара и остатка. Сами промисы и `async`/`await` объяснены в [JavaScript-модуле 12](../../../javascript/modules/12-promises-and-async-await/basics.ru.md); здесь добавляются типы — обобщения ([модуль 06](../06-generics/basics.ru.md)) и сужение `unknown` в `catch` ([модуль 05](../05-unions-and-narrowing/basics.ru.md)).

К концу модуля читатель умеет:

- аннотировать `async`-функции типом `Promise<T>` и читать вывод типов;
- создавать промис через `new Promise<T>` и писать типизированный `delay`;
- обрабатывать ошибку в `catch` с типом `unknown`;
- выполнять запросы параллельно через `Promise.all` и `Promise.allSettled` с сохранением типов;
- знать, какие ошибки с `await` компилятор находит, а какие нет.

## Зачем типы для асинхронного кода

Промис в JavaScript — просто объект; без типов легко перепутать «значение» и «обещание значения». TypeScript делает это различие видимым: `Promise<User>` и `User` — разные типы, и компилятор не даст использовать одно вместо другого.

## Async-функции и Promise

```ts
interface User { id: number; name: string }

async function getUser(id: number): Promise<User> {
  return { id, name: `user${id}` };      // a plain value: TypeScript wraps it into Promise<User>
}

const user = await getUser(1);            // await unwraps Promise<User> into User
console.log(user.name);
```

```text
user1
```

- Внутри `async`-функции вы возвращаете обычное значение `User`, снаружи получаете `Promise<User>`.
- Аннотация возвращаемого типа обязана быть `Promise<...>`:

```ts
async function count(): number {
  return 1;
}
```

```text
snippet.ts(1,25): error TS1064: The return type of an async function or method must be the global Promise<T> type. Did you mean to write 'Promise<number>'?
```

- Если аннотации нет, тип выводится: для `return 1` это `Promise<number>`.
- Функция без значимого результата возвращает `Promise<void>`:

```ts
async function save(): Promise<void> {
  await Promise.resolve();
}

const r = await save();
console.log(r);
```

```text
undefined
```

## Забытый await

Компилятор сообщает о забытом `await` только там, где тип промиса явно не подходит: при обращении к свойству и в условии.

```ts
interface User { id: number; name: string }
declare function getUser(id: number): Promise<User>;
declare function isAdmin(id: number): Promise<boolean>;

async function main() {
  const user = getUser(1);
  console.log(user.name);
  if (isAdmin(1)) {
    console.log("admin");
  }
}
```

```text
snippet.ts(7,20): error TS2339: Property 'name' does not exist on type 'Promise<User>'.
snippet.ts(8,7): error TS2801: This condition will always return true since this 'Promise<boolean>' is always defined.
```

Ошибка `TS2801` специально предупреждает: промис всегда истинен, поэтому `if (isAdmin(1))` выполнится при любом результате. В остальных местах (например, вызов без `await` как отдельная инструкция) ошибки не будет: см. [плавающие промисы](advanced.ru.md#плавающие-промисы).

## Создание промиса: new Promise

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

У `new Promise` есть параметр типа. Без него вывод даёт `Promise<unknown>`, и результат нельзя использовать как `number`. Пишите `new Promise<T>(...)`.

## Аналогия: талон в очереди

Промис — талон в очереди: не сам результат, а обещание его выдать. `Promise<Product>` — «талон на товар»; чтобы получить товар, нужно дождаться вызова (`await`). Нельзя спросить у талона название товара — компилятор остановит такую попытку (`Property 'name' does not exist on type 'Promise<User>'`). `Promise.all` — взять несколько талонов и ждать, пока вызовут все; `catch` — окно жалоб, куда может прийти что угодно, не только официальная форма `Error`.

```mermaid
sequenceDiagram
    participant C as checkout
    participant O as loadOrder
    participant P as loadProduct
    participant S as loadStock
    C->>O: await loadOrder(1)
    O-->>C: Order
    par in parallel
        C->>P: loadProduct(productId)
        C->>S: loadStock(productId)
    end
    P-->>C: Product
    S-->>C: number
    C-->>C: Promise.all returns [Product, number]
```

## Сценарий: оформление заказа

Три асинхронные функции имитируют внешние вызовы через типизированный `delay<T>`. `checkout` сначала ждёт заказ, затем параллельно запрашивает товар и остаток; результат `Promise.all` — кортеж `[Product, number]`. `main` проверяет успех, ошибку (`catch` с `unknown`) и `Promise.allSettled`. Файл `checkout.ts` проходит `tsc --strict` и запускается напрямую:

```ts
interface Order {
  id: number;
  productId: number;
  qty: number;
}
interface Product {
  id: number;
  title: string;
  priceCents: number;
}

function delay<T>(ms: number, value: T): Promise<T> {
  return new Promise<T>((resolve) => setTimeout(() => resolve(value), ms));
}

async function loadOrder(id: number): Promise<Order> {
  if (id > 100) throw new Error(`order ${id} not found`);
  return delay(20, { id, productId: 7, qty: 3 });
}

async function loadProduct(id: number): Promise<Product> {
  return delay(10, { id, title: "Mug", priceCents: 1200 });
}

async function loadStock(productId: number): Promise<number> {
  return delay(5, productId === 7 ? 4 : 0);
}

async function checkout(orderId: number): Promise<string> {
  const order = await loadOrder(orderId);
  const [product, stock] = await Promise.all([loadProduct(order.productId), loadStock(order.productId)]);
  if (stock < order.qty) return `only ${stock} of ${product.title} left`;
  return `${product.title} x${order.qty} = ${(product.priceCents * order.qty) / 100}`;
}

async function main(): Promise<void> {
  console.log(await checkout(1));

  try {
    await checkout(500);
  } catch (e) {
    console.log(e instanceof Error ? `error: ${e.message}` : `unknown error: ${String(e)}`);
  }

  const results = await Promise.allSettled([checkout(1), checkout(500)]);
  for (const r of results) {
    console.log(r.status === "fulfilled" ? `ok: ${r.value}` : `failed: ${(r.reason as Error).message}`);
  }

  const started = Date.now();
  await Promise.all([delay(50, "a"), delay(50, "b")]);
  console.log("parallel took about 50 ms:", Date.now() - started < 90);
}

await main();
```

```text
Mug x3 = 36
error: order 500 not found
ok: Mug x3 = 36
failed: order 500 not found
parallel took about 50 ms: true
```

### Разбор

- `async function loadOrder(...): Promise<Order>` возвращает внутри обычный `Order` (точнее, результат `delay`), а снаружи это `Promise<Order>`. Аннотация `Order` вместо `Promise<Order>` дала бы `TS1064`. Выражение `await loadOrder(orderId)` разворачивает промис, поэтому `order.productId` проверяется как число.
- `Promise.all([loadProduct(...), loadStock(...)])` возвращает кортеж: деструктуризация `[product, stock]` даёт `Product` и `number`, и позиции не путаются. Оба запроса стартуют одновременно: последняя строка вывода `parallel took about 50 ms: true` подтверждает, что два ожидания по 50 мс заняли около 50 мс, а не 100.
- `checkout(500)` бросает `Error`, и в `catch (e)` переменная `e` имеет тип `unknown` (режим `strict`, опция `useUnknownInCatchVariables`): бросить можно любое значение. Поэтому используется `e instanceof Error`; обращение `e.message` без проверки не скомпилируется (`TS18046`). Вывод `error: order 500 not found` получен через проверенную ветку.
- `Promise.allSettled` возвращает для каждого промиса `PromiseSettledResult`: объект либо `{ status: "fulfilled", value }`, либо `{ status: "rejected", reason }`. Проверка `r.status === "fulfilled"` сужает тип (размеченное объединение, [модуль 05](../05-unions-and-narrowing/basics.ru.md)), поэтому `r.value` доступно только в нужной ветке. `reason` имеет тип `any`, что и требует явного приведения `as Error`. Строки вывода `ok: ...` и `failed: ...` показывают, что одна неудача не отменила другой результат — в отличие от `Promise.all`, который отклоняется при первой же ошибке.
- Типизированный `delay<T>(ms, value: T): Promise<T>` создаёт промис через `new Promise<T>(...)`. Без `<T>` вывод дал бы `Promise<unknown>`, и результат нельзя было бы использовать как `Order` (проверено в «Попробуйте сами»).

## Когда что использовать

| Ситуация | Что писать | Заметка |
|---|---|---|
| функция с ожиданием | `async f(): Promise<T>` | внутри — значение `T` |
| ожидание результата | `await p` | `Promise<T>` → `T` |
| создать промис | `new Promise<T>(...)` | без `<T>` — `unknown` |
| независимые запросы | `Promise.all([...])` | кортеж типов; отклоняется при первой ошибке |
| нужны все исходы | `Promise.allSettled([...])` | `fulfilled` / `rejected` |
| первый ответ | `Promise.race([...])` | |
| ошибка | `catch (e)` + `instanceof` | `e` — `unknown` |
| результат функции без `await` | `Awaited<ReturnType<F>>` | |

Сравнение: в C# аналог — `Task<T>` и `async`/`await` ([C#: async/await](../../../csharp/overview.ru.md)), в Python — корутины и `asyncio` ([Python: asyncio](../../../python/modules/14-asyncio/basics.ru.md)). Главное отличие TypeScript: компилятор не обязывает ждать промис. Если вызвать `loadOrder(1);` и не поставить `await`, ошибки нет — промис «потеряется» вместе с возможной ошибкой. Поэтому в проектах включают правило линтера `no-floating-promises` ([модуль 21](../21-typescript-in-production/overview.ru.md)).

## Попробуйте сами

1. Напишите `const name = getName(); console.log(name.toUpperCase());` без `await`, где `getName(): Promise<string>`. Что скажет `tsc`?
2. Вызовите `getName();` отдельной инструкцией без `await`, а также `[1, 2].forEach(async (n) => { await getName(); })`. Будут ли ошибки?
3. Создайте `new Promise((resolve) => resolve(1))` и присвойте `await` от него переменной типа `number`.

<details>
<summary>Ответы</summary>

1. `error TS2339: Property 'toUpperCase' does not exist on type 'Promise<string>'.` А условие `if (getName())` даёт `TS2801: This condition will always return true`.
2. Нет, `tsc` молчит: потерянный промис и `async`-обратный вызов в `forEach` проходят проверку. Выполнение: `forEach` не ждёт обратных вызовов, а ошибка внутри них станет необработанным отклонением. Такие случаи ловит линтер.
3. `error TS2322: Type 'unknown' is not assignable to type 'number'`: без `<number>` тип промиса — `Promise<unknown>`. Исправление — `new Promise<number>(...)`.

</details>

## Ошибки в catch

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

В режиме `strict` (опция `useUnknownInCatchVariables`) переменная в `catch` имеет тип `unknown`: бросить можно что угодно, не только `Error`. Сужайте тип проверкой:

```ts
async function fail(): Promise<never> {
  throw new Error("boom");
}

try {
  await fail();
} catch (e) {
  if (e instanceof Error) console.log("Error:", e.message);
  else console.log("not an Error:", e);
}
```

```text
Error: boom
```

Подробнее о проверках на границах — в модуле [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md).

## Несколько промисов: Promise.all

```ts
const a = Promise.resolve(1);
const b = Promise.resolve("two");

const [n, s] = await Promise.all([a, b]);
const first: never = n;        // reveal the inferred types
const second: never = s;
const list = await Promise.all([a, a, a]);
const l: never = list;
```

```text
snippet.ts(5,7): error TS2322: Type 'number' is not assignable to type 'never'.
snippet.ts(6,7): error TS2322: Type 'string' is not assignable to type 'never'.
snippet.ts(8,7): error TS2322: Type '[number, number, number]' is not assignable to type 'never'.
```

`Promise.all` принимает массив-кортеж и возвращает кортеж результатов: типы позиций сохраняются, значения не-промисов (`true`) тоже допустимы:

```ts
const wait = <T,>(ms: number, v: T) => new Promise<T>((r) => setTimeout(r, ms, v));
const [n, s, flag] = await Promise.all([wait(5, 1), wait(1, "two"), true]);
console.log(n + 1, s.toUpperCase(), flag);
```

```text
2 TWO true
```

## Ошибки новичков

- Аннотировать `async`-функцию типом `T`, а не `Promise<T>`.
- Использовать `new Promise(...)` без `<T>` и получать `unknown`.
- Считать, что `forEach(async ...)` дождётся колбэков: тип это не проверяет (см. [продвинутую теорию](advanced.ru.md#плавающие-промисы)).
- Писать `catch (e)` и сразу `e.message`.

## Итоги

- `async`-функция возвращает `Promise<T>`; `await` превращает `Promise<T>` в `T`.
- Промис создают как `new Promise<T>(...)`: без параметра типа получится `unknown`.
- `catch (e)` даёт `unknown`: ошибку сужают через `instanceof`.
- `Promise.all` сохраняет типы позиций в кортеже, `allSettled` возвращает размеченные результаты.
- Компилятор не требует `await`: потерянные промисы ловит линтер.

**Дальше:** тип `unknown` в `catch` — частный случай общей проблемы: данные снаружи (ответ сети, JSON, ввод пользователя) компилятор проверить не может. Как их проверять во время выполнения и связывать с типами — в модуле [«Ошибки и валидация»](../13-errors-and-validation/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md), [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/basics.ru.md)

## Источники

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript: TSConfig, useUnknownInCatchVariables](https://www.typescriptlang.org/tsconfig/#useUnknownInCatchVariables)
- [TypeScript 4.5: тип Awaited](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
