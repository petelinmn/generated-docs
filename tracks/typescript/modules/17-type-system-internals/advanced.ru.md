---
title: "Устройство системы типов: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Устройство системы типов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Вариантность

Для обобщённого типа вопрос такой: если `Dog` — подтип `Animal`, как соотносятся `F<Dog>` и `F<Animal>`? Параметры функций **контравариантны**: обработчик `Animal` годится там, где нужен обработчик `Dog`, но не наоборот (при включённом `strictFunctionTypes`, входит в `strict`):

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

type Handler<T> = (x: T) => void;
const onAnimal: Handler<Animal> = (a) => console.log(a.name);
const onDog: Handler<Dog> = onAnimal;        // OK: parameters are contravariant
const bad: Handler<Animal> = onDog;          // error under strictFunctionTypes
```

```text
snippet.ts(7,7): error TS2322: Type 'Handler<Dog>' is not assignable to type 'Handler<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

Аннотации `out` и `in` на параметре типа выражают это явно, и компилятор проверяет их по телу интерфейса:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

interface Producer<out T> { get(): T }
interface Consumer<in T> { put(x: T): void }

declare const pd: Producer<Dog>;
const pa: Producer<Animal> = pd;             // out: covariant
declare const ca: Consumer<Animal>;
const cd: Consumer<Dog> = ca;                // in: contravariant
declare const dogConsumer: Consumer<Dog>;
const wrong: Consumer<Animal> = dogConsumer;
```

```text
snippet.ts(12,7): error TS2322: Type 'Consumer<Dog>' is not assignable to type 'Consumer<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

## Двувариантные методы

Параметры, объявленные как **методы** (`put(x: T): void`), сравниваются двувариантно: для совместимости с реальными API компилятор допускает обе стороны. В примере это приводит к ошибке во время выполнения:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

interface Box<T> { put(x: T): void }
const dogBox: Box<Dog> = { put(d) { console.log(d.bark()); } };
const animalBox: Box<Animal> = dogBox;       // allowed: method parameters are bivariant
animalBox.put(new Animal());
```

```text
snippet.ts:5
const dogBox: Box<Dog> = { put(d) { console.log(d.bark()); } };
                                                  ^

TypeError: d.bark is not a function

Node.js v24.15.0
```

Если нужна строгая проверка, объявляйте член как свойство-функцию: `put: (x: T) => void`:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

interface Box<T> { put: (x: T) => void }
declare const dogBox: Box<Dog>;
const animalBox: Box<Animal> = dogBox;       // error: a function-valued property is checked strictly
```

```text
snippet.ts(6,7): error TS2322: Type 'Box<Dog>' is not assignable to type 'Box<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

## Места, где система типов неточна

**Массивы ковариантны.** `Dog[]` присваивается `Animal[]`, и добавление `Animal` ломает исходный массив:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

const dogs: Dog[] = [new Dog()];
const animals: Animal[] = dogs;              // arrays are covariant
animals.push(new Animal());
console.log(dogs[1].bark());
```

```text
snippet.ts:7
console.log(dogs[1].bark());
                    ^

TypeError: dogs[1].bark is not a function

Node.js v24.15.0
```

**`any` совместим со всем** и отключает проверку для всей цепочки:

```ts
const raw: any = JSON.parse('"text"');
const n: number = raw;                       // any is assignable to everything
console.log(n.toFixed(1));
```

```text
snippet.ts:3
console.log(n.toFixed(1));
              ^

TypeError: n.toFixed is not a function

Node.js v24.15.0
```

**Утверждение `!`** убирает `undefined` из типа, но не проверяет значение:

```ts
const m = new Map<string, number>();
const v = m.get("a")!;                       // an assertion: no run-time check
console.log(v.toFixed(1));
```

```text
snippet.ts:3
console.log(v.toFixed(1));
              ^

TypeError: Cannot read properties of undefined (reading 'toFixed')

Node.js v24.15.0
```

**Лишние свойства** проходят вне свежих литералов — и остаются в объекте:

```ts
interface A { a: number }
function keys(o: A) { return Object.keys(o); }

const withExtra = { a: 1, hidden: true };
console.log(keys(withExtra));                // the extra property is passed through
```

```text
[ 'a', 'hidden' ]
```

**Индексные сигнатуры** обещают значение для любого ключа (опция `noUncheckedIndexedAccess` из [модуля 08](../08-modules-and-tsconfig/overview.ru.md) добавляет `undefined`):

```ts
const dict: Record<string, number> = { a: 1 };
const n: number = dict["missing"];           // the type is number, the value is undefined
console.log(n + 1);
```

```text
NaN
```

**`readonly` не участвует в совместимости:** свойство только для чтения можно присвоить изменяемому типу:

```ts
interface Mutable { n: number }
interface Frozen { readonly n: number }

const f: Frozen = { n: 1 };
const m: Mutable = f;                        // readonly is not part of assignability
m.n = 2;
console.log(f.n);
```

```text
2
```

**Числовые перечисления.** В TypeScript 7.0.2 литерал `42` не присваивается типу перечисления с членами `0` и `1`:

```ts
enum Color { Red, Green }
const c: Color = 42;
```

```text
snippet.ts(2,7): error TS2322: Type '42' is not assignable to type 'Color'.
```

## Брендированные типы

Структурная типизация не отличает `UserId` от обычной строки. «Бренд» — пересечение с типом-меткой — создаёт нечто близкое к номинальным типам:

```ts
type UserId = string & { readonly __brand: "UserId" };
const mk = (s: string) => s as UserId;
function load(id: UserId) { return id; }

load(mk("u1"));
load("u1");
```

```text
snippet.ts(6,6): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

## const-параметры типа и unique symbol

Модификатор `const` на параметре типа выводит литералы и `readonly`-кортежи, как `as const`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function tuple<const T extends readonly unknown[]>(...xs: T): T {
  return xs;
}
const t = tuple(1, "a");
type _1 = Expect<Equal<typeof t, readonly [1, "a"]>>;
console.log(t);
```

```text
[ 1, 'a' ]
```

`unique symbol` — подтип `symbol`, который совместим только с самим собой:

```ts
declare const sym: unique symbol;
const a: typeof sym = sym;
const b: symbol = a;                         // a unique symbol is a subtype of symbol
const c: typeof sym = Symbol();
```

```text
snippet.ts(4,7): error TS2322: Type 'typeof c' is not assignable to type 'typeof sym'.
```

## Частые ошибки

- **Ожидание номинальной типизации:** два интерфейса с одинаковыми полями взаимозаменяемы.
- **`as` вместо проверки** (см. [модуль 13](../13-errors-and-validation/overview.ru.md)).
- **Метод вместо свойства-функции**, когда нужна строгая проверка параметров.
- **Мутация через ковариантный массив** — используйте `readonly Animal[]`.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)

## Источники

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript 4.7: variance annotations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html)
- [TypeScript 5.0: const type parameters](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html)
- [TSConfig: strictFunctionTypes](https://www.typescriptlang.org/tsconfig/#strictFunctionTypes)
