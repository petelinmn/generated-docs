---
title: "Служебные типы: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Служебные типы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Тип | Определение (смысл) | Замечания |
|---|---|---|
| `Partial<T>` | `{ [K in keyof T]?: T[K] }` | поверхностный |
| `Required<T>` | `{ [K in keyof T]-?: T[K] }` | убирает `?` |
| `Readonly<T>` | `{ readonly [K in keyof T]: T[K] }` | поверхностный |
| `Pick<T, K extends keyof T>` | выбранные ключи | проверяет ключи |
| `Omit<T, K extends keyof any>` | без ключей | не проверяет ключи, не распределяется |
| `Record<K extends keyof any, V>` | словарь по ключам | |
| `Exclude<U, X>` | `U extends X ? never : U` | распределяется |
| `Extract<U, X>` | `U extends X ? U : never` | распределяется |
| `NonNullable<T>` | `T & {}` | убирает `null` и `undefined` |
| `ReturnType<F>` | результат функции | |
| `Parameters<F>` | кортеж параметров | |
| `ConstructorParameters<C>` | параметры конструктора | |
| `InstanceType<C>` | тип экземпляра | |
| `ThisParameterType<F>` / `OmitThisParameter<F>` | `this` функции / без него | |
| `ThisType<T>` | маркер контекста `this` | требует `noImplicitThis` |
| `Awaited<T>` | результат `await` | рекурсивный |
| `NoInfer<T>` | блокирует вывод | TS 5.4+ |
| `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` | строковые литералы | встроены в компилятор |

## Внутреннее устройство

Большинство служебных типов — обычные отображаемые и условные типы, записанные в `lib.es5.d.ts` (например, `type Partial<T> = { [P in keyof T]?: T[P] }`). Строковые `Uppercase` и другие — «встроенные» (intrinsic) типы: их реализует сам компилятор, на языке типов их не выразить. `Awaited` — рекурсивный условный тип, который учитывает thenable-объекты. Гомоморфные отображения (`in keyof T`) сохраняют модификаторы и «проходят» сквозь объединения и массивы, а `Omit` построен на `Pick<T, Exclude<keyof T, K>>` и теряет эту распределяемость.

## Подвохи

- **`Omit` не проверяет ключи:** опечатка молча ничего не исключает (см. основы).
- **`Omit` и объединения:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type A = { kind: "a"; a: number; shared: string };
type B = { kind: "b"; b: number; shared: string };
type U = A | B;
type O1 = Omit<U, "shared">;                      // Omit does not distribute: keys of the union
type DistOmit<T, K extends PropertyKey> = T extends unknown ? Omit<T, K> : never;   // T is a naked parameter: distributes
type O2 = DistOmit<U, "shared">;
type _1 = Expect<Equal<keyof O1, "kind">>;
type _2 = Expect<Equal<O2, { kind: "a"; a: number } | { kind: "b"; b: number }>>;
console.log("checked");
```

```text
checked
```

- **`Partial` позволяет явный `undefined`** при включённом `exactOptionalPropertyTypes` — нет: тогда `undefined` запрещён; без опции — допускается.
- **`Readonly` поверхностен:**

```ts
interface Cfg { db: { host: string }; tags: string[] }
const c: Readonly<Cfg> = { db: { host: "h" }, tags: ["a"] };
c.db.host = "other";           // Readonly is shallow
c.tags.push("b");
console.log(c);
```

```text
{ db: { host: 'other' }, tags: [ 'a', 'b' ] }
```

- **`ReturnType` от перегруженной функции** берёт последнюю сигнатуру.
- **`NonNullable<T>` равен `T & {}`:** для `unknown` даёт `{}`.
- **`Record<string, V>` и `noUncheckedIndexedAccess`:** без опции чтение по ключу типизируется как `V`, а не `V | undefined`.

## Компромиссы и альтернативы

- **Служебные типы или отдельные интерфейсы:** служебные типы синхронизируются с исходным типом автоматически, но ухудшают читаемость сообщений об ошибках.
- **Своё определение или `type-fest`:** `type-fest` даёт `PartialDeep`, `SetOptional`, `Simplify` и сотни других; своё определение — без зависимости.
- **`Record` или `Map`:** `Record` — тип объекта, `Map` — настоящая структура данных с любыми ключами.

## Вопросы с собеседований

<details><summary>1. Что делает `Partial<T>`?</summary>

Делает все свойства `T` необязательными (на верхнем уровне); используется для патчей и частичных обновлений.

→ [основы](basics.ru.md#partial-required-readonly)

</details>

<details><summary>2. Чем `Pick` отличается от `Omit`?</summary>

`Pick<T, K>` выбирает перечисленные ключи и проверяет их существование; `Omit<T, K>` исключает ключи и не проверяет, что они есть.

→ [основы](basics.ru.md#pick-и-omit)

</details>

<details><summary>3. Как получить тип результата асинхронной функции?</summary>

`Awaited<ReturnType<typeof f>>`.

→ [основы](basics.ru.md#awaited)

</details>

<details><summary>4. Что делают `Exclude` и `Extract`?</summary>

Фильтруют объединение: `Exclude<U, X>` убирает члены, подходящие под `X`, `Extract<U, X>` оставляет только их.

→ [основы](basics.ru.md#exclude-extract-nonnullable)

</details>

<details><summary>5. Глубок ли `Readonly`?</summary>

Нет: он действует только на верхний уровень; вложенные объекты и массивы остаются изменяемыми. Глубокую версию пишут рекурсивным типом.

→ [продвинутая теория](advanced.ru.md#глубокие-версии)

</details>

<details><summary>6. Зачем `NoInfer`?</summary>

Запрещает выводу `T` использовать данную позицию: `T` определяется по другим аргументам, а эта позиция проверяется против него.

→ [продвинутая теория](advanced.ru.md#noinfer)

</details>

<details><summary>7. Почему `Omit` не распределяется по объединению?</summary>

Он построен на `Pick<T, Exclude<keyof T, K>>`, где `keyof (A | B)` — только общие ключи; нужен условный тип для распределения.

→ [продвинутая теория](advanced.ru.md#omit-и-объединения)

</details>

<details><summary>8. Как сделать необязательными только некоторые поля?</summary>

`Omit<T, K> & Partial<Pick<T, K>>`.

→ [продвинутая теория](advanced.ru.md#комбинирование-partialby-и-requiredby)

</details>

<details><summary>9. Что такое intrinsic-типы?</summary>

`Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize`: их реализует сам компилятор, в языке типов они не выражаются.

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Что даст `ReturnType` для перегруженной функции?</summary>

Результат последней перегрузки.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>11. Что такое гомоморфное отображение?</summary>

Отображение по `keyof T`: сохраняет модификаторы `?` и `readonly` исходных свойств.

→ [продвинутая теория](advanced.ru.md#модификаторы-и-гомоморфные-отображения)

</details>

<details><summary>12. Чем `Record<string, V>` отличается от `Map<string, V>`?</summary>

`Record` — тип обычного объекта (ключи — строки/символы, унаследованные свойства), `Map` — структура с любыми ключами и порядком вставки.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)

## Источники

- [TypeScript: lib.es5.d.ts — определения служебных типов](https://github.com/microsoft/TypeScript/blob/main/src/lib/es5.d.ts)
- [TypeScript Handbook: Utility Types](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript: exactOptionalPropertyTypes](https://www.typescriptlang.org/tsconfig/#exactOptionalPropertyTypes)
