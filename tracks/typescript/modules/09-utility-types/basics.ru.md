---
title: "Служебные типы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Служебные типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Во фрагментах с проверкой типов использован помощник `Equal`/`Expect` (он задан в первых двух строках каждого примера): если тип не совпал бы с заявленным, пример не скомпилировался бы.

## О чём этот модуль

В прикладном коде один и тот же объект появляется в нескольких видах: полный товар из базы, данные для создания (без `id`), патч для обновления (все поля необязательны), публичная карточка (без себестоимости). Описывать каждый вид вручную значит рано или поздно получить расхождение. Служебные типы (utility types) выводят производные типы из одного источника. Сквозной пример — каталог магазина: товар и операции над ним. Опираются на описание объектов ([модуль 03](../03-objects-and-interfaces/basics.ru.md)) и обобщения ([модуль 06](../06-generics/basics.ru.md)): служебный тип — это обобщённый псевдоним со встроенным именем.

К концу модуля читатель умеет:

- получать производные типы объекта: `Partial`, `Required`, `Readonly`, `Pick`, `Omit`;
- задавать словари с фиксированным набором ключей через `Record`;
- фильтровать объединения: `Exclude`, `Extract`, `NonNullable`;
- извлекать типы из функций: `Parameters`, `ReturnType`, `Awaited`;
- знать ограничения: `Partial` поверхностный, `Omit` не проверяет ключи.

## Partial, Required, Readonly

```ts
interface User { id: number; name: string; email?: string }

type Patch = Partial<User>;           // every property optional
function update(u: User, patch: Patch): User {
  return { ...u, ...patch };
}
console.log(update({ id: 1, name: "Ann" }, { name: "Anna" }));

type Full = Required<User>;           // every property required (also removes ?)
const f: Full = { id: 1, name: "A", email: "a@x" };
const ro: Readonly<User> = { id: 1, name: "A" };
console.log(f, ro);
```

```text
{ id: 1, name: 'Anna' }
{ id: 1, name: 'A', email: 'a@x' } { id: 1, name: 'A' }
```

```ts
interface User { id: number; name: string; email?: string }
const f: Required<User> = { id: 1, name: "A" };
const ro: Readonly<User> = { id: 1, name: "A" };
ro.name = "B";
```

```text
snippet.ts(2,7): error TS2741: Property 'email' is missing in type '{ id: number; name: string; }' but required in type 'Required<User>'.
snippet.ts(4,4): error TS2540: Cannot assign to 'name' because it is a read-only property.
```

`Partial` делает свойства необязательными, `Required` — обязательными (и убирает `?`), `Readonly` запрещает присваивание. Все три действуют только на верхнем уровне.

## Pick и Omit

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface User { id: number; name: string; email: string; password: string }

type Public = Omit<User, "password">;
type Brief = Pick<User, "id" | "name">;
type _1 = Expect<Equal<Public, { id: number; name: string; email: string }>>;
type _2 = Expect<Equal<Brief, { id: number; name: string }>>;

const pub: Public = { id: 1, name: "Ann", email: "a@x" };
const brief: Brief = { id: 1, name: "Ann" };
console.log(pub, brief);
```

```text
{ id: 1, name: 'Ann', email: 'a@x' } { id: 1, name: 'Ann' }
```

```ts
interface User { id: number; name: string }
type Wrong = Omit<User, "idd">;       // Omit does not check keys: no error
const w: Wrong = { id: 1, name: "x" };
type Right = Pick<User, "idd">;
```

```text
snippet.ts(4,25): error TS2344: Type '"idd"' does not satisfy the constraint 'keyof User'.
```

`Pick` проверяет, что ключи существуют, а `Omit` — нет: опечатка `"idd"` в `Omit` просто ничего не исключит.

## Record

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Role = "admin" | "user" | "guest";
const perms: Record<Role, string[]> = {
  admin: ["read", "write"],
  user: ["read"],
  guest: [],
};
type _1 = Expect<Equal<keyof typeof perms, Role>>;
console.log(perms.admin);

const counts: Record<string, number> = {};
counts["a"] = (counts["a"] ?? 0) + 1;
console.log(counts);
```

```text
[ 'read', 'write' ]
{ a: 1 }
```

```ts
type Role = "admin" | "user";
const perms: Record<Role, number> = { admin: 1 };
```

```text
snippet.ts(2,7): error TS2741: Property 'user' is missing in type '{ admin: number; }' but required in type 'Record<Role, number>'.
```

## Exclude, Extract, NonNullable

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type T = "a" | "b" | 1 | 2 | null | undefined;
type S = Extract<T, string>;                 // "a" | "b"
type N = Exclude<T, string>;                 // 1 | 2 | null | undefined
type NN = NonNullable<T>;                    // "a" | "b" | 1 | 2
type _1 = Expect<Equal<S, "a" | "b">>;
type _2 = Expect<Equal<N, 1 | 2 | null | undefined>>;
type _3 = Expect<Equal<NN, "a" | "b" | 1 | 2>>;
const x: NN = 1;
console.log(x);
```

```text
1
```

## Типы из функций и классов

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function make(id: number, name: string) {
  return { id, name, tags: [] as string[] };
}
type P = Parameters<typeof make>;            // [id: number, name: string]
type R = ReturnType<typeof make>;
type _1 = Expect<Equal<P, [id: number, name: string]>>;
type _2 = Expect<Equal<R, { id: number; name: string; tags: string[] }>>;

const args: P = [1, "a"];
console.log(make(...args));
```

```text
{ id: 1, name: 'a', tags: [] }
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
class Point { constructor(public x: number, public y: number) {} }
type CP = ConstructorParameters<typeof Point>;
type IT = InstanceType<typeof Point>;
type _1 = Expect<Equal<CP, [x: number, y: number]>>;
type _2 = Expect<Equal<IT, Point>>;

const args: CP = [1, 2];
const p: IT = new Point(...args);
console.log(p);
```

```text
Point { x: 1, y: 2 }
```

## Awaited

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
async function load() { return { ok: true }; }
type L = Awaited<ReturnType<typeof load>>;
type _1 = Expect<Equal<L, { ok: boolean }>>;
type _2 = Expect<Equal<Awaited<Promise<Promise<number>>>, number>>;
type _3 = Expect<Equal<Awaited<number | Promise<string>>, number | string>>;
const l: L = { ok: true };
console.log(l);
```

```text
{ ok: true }
```

## Строковые служебные типы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type U = Uppercase<"abc">;
type L = Lowercase<"ABC">;
type C = Capitalize<"abc">;
type Un = Uncapitalize<"ABC">;
type _1 = Expect<Equal<U, "ABC">>;
type _2 = Expect<Equal<L, "abc">>;
type _3 = Expect<Equal<C, "Abc">>;
type _4 = Expect<Equal<Un, "aBC">>;
const c: C = "Abc";
console.log(c);
```

```text
Abc
```

## Аналогия: шаблон документа и его копии

Есть один полный бланк товара. Из него делают копии: для создания — копия без номера (его выдаёт система), для правки — копия, где все графы можно оставить пустыми, для публикации — копия с заклеенной графой «себестоимость». Исправление бланка автоматически попадает в копии, потому что они ссылаются на оригинал. Заклеить графу, которой нет в бланке, можно без предупреждения — это ловушка `Omit`.

```mermaid
flowchart TD
    P[Product] -->|Omit id| C[CreateProduct]
    C -->|Partial| U[UpdateProduct]
    P -->|Omit costCents| PU[PublicProduct]
    P -->|Pick id, title| K[ProductCard]
    F[createProduct] -->|Parameters| A[CreateArgs]
    F -->|Awaited ReturnType| R[Created]
```

## Сценарий: виды одного товара

Интерфейс `Product` — единственный источник; `CreateProduct`, `UpdateProduct`, `PublicProduct` и `ProductCard` выведены из него. Функции `createProduct` и `updateProduct` работают с этими видами, а типы аргументов и результата берутся из самой функции. Файл `api.ts` проходит `tsc --strict` и запускается напрямую (верхнеуровневый `await` допустим в модуле ESM):

```ts
type Category = "mugs" | "tea";

interface Product {
  id: number;
  title: string;
  category: Category;
  priceCents: number;
  costCents: number;
  note?: string;
}

type CreateProduct = Omit<Product, "id">;
type UpdateProduct = Partial<CreateProduct>;
type PublicProduct = Omit<Product, "costCents">;
type ProductCard = Pick<Product, "id" | "title">;

const db = new Map<number, Product>();
let nextId = 1;

async function createProduct(input: CreateProduct): Promise<Product> {
  const product: Product = { id: nextId++, ...input };
  db.set(product.id, product);
  return product;
}

function updateProduct(id: number, patch: UpdateProduct): Product | undefined {
  const current = db.get(id);
  if (!current) return undefined;
  const updated: Product = { ...current, ...patch };
  db.set(id, updated);
  return updated;
}

function toPublic(p: Product): PublicProduct {
  const { costCents, ...rest } = p;
  void costCents;
  return rest;
}

type CreateArgs = Parameters<typeof createProduct>;
type Created = Awaited<ReturnType<typeof createProduct>>;

const args: CreateArgs = [{ title: "Mug", category: "mugs", priceCents: 1200, costCents: 700 }];
const created: Created = await createProduct(...args);
await createProduct({ title: "Green tea", category: "tea", priceCents: 450, costCents: 200 });
updateProduct(created.id, { priceCents: 1100 });

const countByCategory: Record<Category, number> = { mugs: 0, tea: 0 };
for (const p of db.values()) countByCategory[p.category]++;

const cards: ProductCard[] = [...db.values()].map(({ id, title }) => ({ id, title }));

console.log(toPublic(db.get(1)!));
console.log(countByCategory, cards);
```

```text
{ id: 1, title: 'Mug', category: 'mugs', priceCents: 1100 }
{ mugs: 1, tea: 1 } [ { id: 1, title: 'Mug' }, { id: 2, title: 'Green tea' } ]
```

### Разбор

- `Omit<Product, "id">` убирает поле, которое присваивает система; `Partial<CreateProduct>` делает остальные поля необязательными — получился патч. Если в `Product` появится новое обязательное поле, оно автоматически станет обязательным в `CreateProduct`, и все вызывающие места покажут ошибку: в этом смысл единого источника.
- `Parameters<typeof createProduct>` даёт кортеж аргументов, а `Awaited<ReturnType<typeof createProduct>>` — тип результата после `await` (`Product`, а не `Promise<Product>`). Переменная `args` типа `CreateArgs` разворачивается в вызов `createProduct(...args)`. Типы остаются связанными с функцией: изменив её сигнатуру, не нужно искать копии.
- `toPublic` убирает `costCents` при выполнении: деструктуризация `{ costCents, ...rest }` создаёт новый объект без поля. Типовой `Omit` лишь описывает результат: без деструктуризации секретное поле осталось бы в данных, даже если тип его не показывает. Первая строка вывода не содержит `costCents` именно поэтому; `priceCents: 1100` — результат `updateProduct`.
- `Record<Category, number>` требует все ключи: пропуск `tea` или лишний `books` дают ошибки `TS2741` и `TS2353` (проверено в «Попробуйте сами»). Поэтому добавление категории в `Category` заставляет обновить словарь `countByCategory` — вывод `{ mugs: 1, tea: 1 }`.
- `ProductCard` (`Pick<Product, "id" | "title">`) описывает «карточку» для списка. В отличие от `Omit`, `Pick` проверяет, что ключи существуют: `Pick<Product, "titel">` не скомпилируется.

## Когда что использовать

| Задача | Тип | Заметка |
|---|---|---|
| все поля необязательны (патч) | `Partial<T>` | поверхностно |
| все поля обязательны | `Required<T>` | убирает `?` |
| запретить присваивание | `Readonly<T>` | только верхний уровень |
| оставить часть полей | `Pick<T, K>` | `K` проверяется |
| убрать часть полей | `Omit<T, K>` | `K` не проверяется |
| словарь с набором ключей | `Record<K, V>` | требует все ключи |
| убрать варианты из объединения | `Exclude<T, U>` | |
| оставить варианты | `Extract<T, U>` | |
| убрать `null` и `undefined` | `NonNullable<T>` | |
| аргументы, результат функции | `Parameters`, `ReturnType` | |
| результат после `await` | `Awaited<T>` | |

Сравнение: служебные типы — альтернатива ручным DTO-классам и мапперам из C# и Java ([ASP.NET Core](../../../aspnet-core/overview.ru.md)): вместо отдельного класса и конвертации объявляется производный тип, а преобразование данных при необходимости пишется явно, как `toPublic`. В Python похожую роль играют `TypedDict` с `total=False` и `Required`/`NotRequired` ([Python: типы](../../../python/modules/01-environment/basics.ru.md)). Когда нужна своя трансформация, которой нет среди встроенных, пишут отображаемый тип ([модуль «Отображаемые типы»](../11-mapped-and-template-literal-types/basics.ru.md)).

## Попробуйте сами

1. Напишите `Omit<P, "costCent">` с опечаткой и `Pick<P, "costCent">`. Что скажет `tsc`?
2. Присвойте `Partial<P>` вложенный объект с недостающим полем: `{ address: { city: "Berlin" } }`, где `address: { city: string; zip: string }`. Будет ли ошибка?
3. Для `Record<"mugs" | "tea", number>` напишите литерал с лишним ключом `books` и литерал без `tea`. Что сообщит `tsc`?

<details>
<summary>Ответы</summary>

1. Для `Omit` ошибки нет: тип просто ничего не убирает. Для `Pick`: `error TS2344: Type '"costCent"' does not satisfy the constraint 'keyof P'.`
2. Да: `error TS2741: Property 'zip' is missing in type '{ city: string; }' but required in type '{ city: string; zip: string; }'.` `Partial` действует только на верхний уровень; для вложенных полей нужен собственный рекурсивный тип.
3. `error TS2353: Object literal may only specify known properties, and 'books' does not exist in type 'Record<Category, number>'` и `error TS2741: Property 'tea' is missing in type '{ mugs: number; }' but required in type 'Record<Category, number>'`.

</details>

## Итоги

- Служебные типы выводят производные формы объекта из одного источника, и изменение источника распространяется на все формы.
- `Partial`, `Required`, `Readonly` меняют свойства; `Pick` и `Omit` выбирают их; `Record` строит словарь.
- `Exclude`, `Extract`, `NonNullable` фильтруют объединения; `Parameters`, `ReturnType`, `Awaited` берут типы из функций.
- `Omit` не проверяет ключи, `Partial` и `Readonly` поверхностные.
- Тип описывает данные, но не меняет их: секретное поле нужно убрать и в коде.

**Дальше:** в сценарии нет вывода «если тип такой — то такой»: `Exclude` и `NonNullable` внутри устроены как условные типы. Как они работают и как писать свои — в модуле [«Условные типы»](../10-conditional-types/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)

## Источники

- [TypeScript Handbook: Utility Types](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript Handbook: Template Literal Types — Intrinsic String Manipulation Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html#intrinsic-string-manipulation-types)
