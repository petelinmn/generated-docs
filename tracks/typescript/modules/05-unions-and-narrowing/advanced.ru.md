---
title: "Объединения и сужение типов: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Объединения и сужение типов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Проверка исчерпывающести

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rect"; width: number; height: number }
  | { kind: "tri"; base: number; height: number };

function assertNever(x: never): never {
  throw new Error(`unexpected: ${JSON.stringify(x)}`);
}

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.radius ** 2;
    case "rect": return s.width * s.height;
    default: return assertNever(s);
  }
}
```

```text
snippet.ts(14,33): error TS2345: Argument of type '{ kind: "tri"; base: number; height: number; }' is not assignable to parameter of type 'never'.
```

Если добавить в `Shape` вариант `tri` и не обработать его, `assertNever(s)` перестаёт компилироваться: в `s` остаётся необработанный вариант, а не `never`. Тот же приём работает с `const _: never = s`.

## Результат «успех или ошибка»

```ts
type Result<T> = { ok: true; value: T } | { ok: false; error: string };

function parse(s: string): Result<number> {
  const n = Number(s);
  return Number.isNaN(n) ? { ok: false, error: `bad number: ${s}` } : { ok: true, value: n };
}

for (const s of ["42", "x"]) {
  const r = parse(s);
  console.log(r.ok ? r.value * 2 : r.error);
}
```

```text
84
bad number: x
```

Объединение двух размеченных вариантов (`ok: true` / `ok: false`) заменяет исключения там, где ошибка — ожидаемая часть логики.

## Свои предикаты

```ts
interface Cat { meow(): string }
interface Dog { bark(): string }

function isCat(p: Cat | Dog): p is Cat {
  return "meow" in p;
}
function talk(p: Cat | Dog): string {
  return isCat(p) ? p.meow() : p.bark();     // in the else branch p is Dog
}
console.log(talk({ meow: () => "meow" }), talk({ bark: () => "woof" }));

const mixed = [1, "a", null, 2, undefined];
const nums = mixed.filter((x): x is number => typeof x === "number");
console.log(nums);
```

```text
meow woof
[ 1, 2 ]
```

Предикат `p is Cat` сужает аргумент в вызывающем коде; в ветке `else` он автоматически получает оставшийся тип. `filter` с предикатом возвращает массив суженного типа.

## Сужение unknown

```ts
function parse(x: unknown): string {
  if (typeof x === "string") return x;
  if (typeof x === "number") return x.toFixed(0);
  if (Array.isArray(x)) return `list of ${x.length}`;
  if (typeof x === "object" && x !== null && "id" in x) return `id=${String(x.id)}`;
  return "?";
}
console.log(parse("a"), parse(2), parse([1, 2]), parse({ id: 7 }), parse(null));
```

```text
a 2 list of 2 id=7 ?
```

Для объекта неизвестной формы проверяют `typeof x === "object"`, затем `x !== null` и `"id" in x`: `in` сужает `object` до типа с этим свойством.

## Сужение при присваивании

```ts
let v: string | number = "text";
console.log(v.toUpperCase());      // after assignment v is narrowed to string
v = 5;
console.log(v.toFixed());
```

```text
TEXT
5
```

Тип переменной после присваивания сужается до типа присвоенного значения (по объявленному объединению).

## Общие поля у объединения

```ts
type A = { id: number; a: string };
type B = { id: number; b: string };
function f(x: A | B) {
  console.log(x.id);            // a common property is available
  return x.a;                   // a is not on every member
}
```

```text
snippet.ts(5,12): error TS2339: Property 'a' does not exist on type 'A | B'.
  Property 'a' does not exist on type 'B'.
```

## Литеральные объединения и расширение

```ts
type Mode = "r" | "w" | "rw";
function open(path: string, mode: Mode = "r") {
  return `${mode}:${path}`;
}
console.log(open("a"), open("b", "w"));
const m = "rw";                   // the type "rw", assignable to Mode
console.log(open("c", m));
let m2 = "rw";                    // widened to string
open("d", m2);
```

```text
snippet.ts(9,11): error TS2345: Argument of type 'string' is not assignable to parameter of type 'Mode | undefined'.
```

Переменная `let` расширяет литерал до `string` — для литеральных объединений нужны `const` или аннотация (см. [модуль 02](../02-basic-types/overview.ru.md)).

## Сужение и замыкания

```ts
function f(x: string | undefined) {
  if (x === undefined) return "none";
  const g = () => x.length;      // x stays string inside the closure of a const parameter
  return g();
}
console.log(f("abc"), f(undefined));
```

```text
3 none
```

```ts
function f(): string | undefined { return "x"; }
let s = f();
if (s !== undefined) {
  const cb = () => s.length;        // kept (TS 5.4+): s is not reassigned after the check
  console.log(cb());
}
```

```text
1
```

Сужение сохраняется в замыкании, если переменная не меняется после проверки; для переменных `let`, которым присваивают позже, компилятор осторожнее.

## Распределение условных типов

```ts
type ToArray<T> = T extends unknown ? T[] : never;
type A = ToArray<string | number>;            // string[] | number[]
const a: A = ["x"];
const b: A = [1];
console.log(a, b);
```

```text
[ 'x' ] [ 1 ]
```

Условный тип `T extends U ? X : Y` применяется к каждому члену объединения по отдельности — подробности в модуле 10.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [10 · Условные типы и infer](../10-conditional-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)

## Источники

- [TypeScript Handbook: Discriminated unions](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#discriminated-unions)
- [TypeScript Handbook: Exhaustiveness checking](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#exhaustiveness-checking)
- [TypeScript Handbook: Using type predicates](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#using-type-predicates)
