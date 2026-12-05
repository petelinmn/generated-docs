---
title: "Объекты и интерфейсы: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Объекты и интерфейсы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `interface I { a: T }` | форма объекта | сливается при повторном объявлении |
| `type A = { a: T }` | псевдоним | не сливается, может называть любой тип |
| `a?: T` | необязательное свойство | тип `T \| undefined` |
| `readonly a: T` | запрет присваивания | только тип, поверхностно |
| `[k: string]: T` | индексная сигнатура | все свойства обязаны быть совместимы с `T` |
| `[k: number]: T` | числовой индекс | для массивоподобных |
| `(x: A): B` | сигнатура вызова | объект-функция со свойствами |
| `new (x: A): B` | сигнатура конструктора | |
| `m(): void` / `m: () => void` | метод / свойство-функция | методы сравниваются бивариантно |
| `extends` | расширение интерфейса | конфликт типов — ошибка |
| `&` | пересечение | конфликт даёт `never` у свойства |
| `keyof T` | имена свойств | объединение литералов |
| `T[K]` | тип свойства | индексированный доступ |
| `implements` | проверка класса | кода не добавляет |

Параметры `tsconfig`: `exactOptionalPropertyTypes`, `noUncheckedIndexedAccess`, `noPropertyAccessFromIndexSignature` (требует `d["x"]` для индексных свойств).

## Внутреннее устройство

Совместимость определяется структурно: компилятор сравнивает наборы свойств рекурсивно и кэширует результаты сравнений пар типов. Проверка избыточных свойств — отдельное правило, применяемое к «свежим» литералам объектов (тип литерала помечен как «fresh» до первого присваивания). Интерфейсы хранятся как именованные типы и сравниваются по ссылке быстрее, чем пересечения; поэтому для больших форм `interface ... extends` обычно дешевле, чем `&`. Все объектные типы стираются при компиляции: во время выполнения остаётся только значение.

## Подвохи

- **Конфликт при пересечении:**

```ts
type A = { a: string } & { a: number };
declare const x: A;
const t: A["a"] = x.a;      // the property type is never
type IsNever = [A["a"]] extends [never] ? "never" : "not never";
const check: IsNever = "never";
console.log(check);
```

Для свойства `a` получается `never`, а переменная такого типа создать нельзя.

- **Методы бивариантны:** параметр метода сравнивается в обе стороны, а параметр свойства-функции — только контравариантно (при `strictFunctionTypes`):

```ts
interface Animal { name: string }
interface Dog extends Animal { bark(): void }

interface WithMethod { handle(a: Animal): void }
interface WithProp { handle: (a: Animal) => void }

const narrow = (d: Dog) => d.bark();
const m: WithMethod = { handle: narrow };      // accepted: methods are bivariant
const p: WithProp = { handle: narrow };        // rejected under strictFunctionTypes
```

```text
snippet.ts(9,23): error TS2322: Type '(d: Dog) => void' is not assignable to type '(a: Animal) => void'.
  Types of parameters 'd' and 'a' are incompatible.
    Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```
- **Индексная сигнатура заставляет все свойства быть совместимыми:**

```ts
interface Bad {
  [key: string]: number;
  name: string;
}
```

```text
snippet.ts(3,3): error TS2411: Property 'name' of type 'string' is not assignable to 'string' index type 'number'.
```

- **`readonly` не мешает получить изменяемую ссылку:** `const copy: { items: string[] } = b;` скомпилируется, потому что `readonly` не влияет на совместимость.
- **Тип `Object` и `{}`:** принимают почти всё, включая примитивы.
- **Класс с `private` полем структурно не сопоставляется с обычным объектом**, даже если форма совпадает.

## Компромиссы и альтернативы

- **`interface` или `type`:** для публичных контрактов и расширяемых типов — `interface`; для объединений и вычислений над типами — `type`.
- **Классы или объекты:** функции и простые объекты часто заменяют классы; структурная типизация не требует иерархий.
- **Словарь или `Map`:** `Map` безопасен для произвольных ключей и не страдает от ключей-прототипов (`__proto__`).

## Вопросы с собеседований

<details><summary>1. Чем `interface` отличается от `type`?</summary>

Для объектов почти ничем; `interface` сливается при повторном объявлении и расширяется через `extends`, `type` может называть любой тип (объединение, кортеж) и не сливается.

→ [основы](basics.ru.md#псевдонимы-типов)

</details>

<details><summary>2. Что такое структурная типизация?</summary>

Совместимость определяется формой (набором свойств), а не именем или происхождением типа: класс, литерал и результат функции взаимозаменяемы при совпадении формы.

→ [основы](basics.ru.md#структурная-типизация)

</details>

<details><summary>3. Что такое проверка избыточных свойств?</summary>

Литерал объекта, присваиваемый типу напрямую, не может иметь лишних свойств; для переменной с тем же значением проверки нет.

→ [основы](basics.ru.md#проверка-избыточных-свойств)

</details>

<details><summary>4. Защищает ли `readonly` от изменения?</summary>

Только на уровне типов и поверхностно: содержимое массива остаётся изменяемым, а приведение к изменяемому типу компилируется.

→ [продвинутая теория](advanced.ru.md#readonly-поверхностен)

</details>

<details><summary>5. Что делает `exactOptionalPropertyTypes`?</summary>

Различает отсутствие свойства и значение `undefined`: `{ retries: undefined }` перестаёт подходить к `retries?: number`.

→ [продвинутая теория](advanced.ru.md#необязательное-поле-и-undefined)

</details>

<details><summary>6. Зачем `noUncheckedIndexedAccess`?</summary>

Добавляет `undefined` к результату доступа по индексу и ключу словаря, потому что значения может не быть.

→ [продвинутая теория](advanced.ru.md#индексные-сигнатуры-и-nouncheckedindexedaccess)

</details>

<details><summary>7. Как работает слияние деклараций?</summary>

Несколько `interface` с одним именем объединяются в один; так расширяют типы библиотек и глобальные объекты. Для `type` это ошибка.

→ [продвинутая теория](advanced.ru.md#слияние-деклараций-и-повторное-объявление)

</details>

<details><summary>8. Что получится при пересечении `{ a: string } & { a: number }`?</summary>

Тип свойства `a` — `never`; значения такого типа создать нельзя.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>9. Что описывает `keyof T`?</summary>

Объединение имён свойств `T` в виде литеральных типов; вместе с `T[K]` позволяет типобезопасно читать свойства по ключу.

→ [продвинутая теория](advanced.ru.md#keyof-и-обобщённый-доступ)

</details>

<details><summary>10. Почему индексная сигнатура ограничивает остальные свойства?</summary>

Все свойства обязаны быть совместимы с типом значения индекса: `[k: string]: number` не допускает `name: string`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>11. Что делает `implements`?</summary>

Проверяет, что класс соответствует интерфейсу; кода и наследования не добавляет.

→ [продвинутая теория](advanced.ru.md#классы-и-интерфейсы)

</details>

<details><summary>12. Что быстрее для компилятора: `interface extends` или `&`?</summary>

Обычно `interface extends`: интерфейсы — именованные типы, кэшируются и сравниваются по ссылке.

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
- [TypeScript Wiki: Performance — Preferring Interfaces Over Intersections](https://github.com/microsoft/TypeScript/wiki/Performance#preferring-interfaces-over-intersections)
- [TypeScript: strictFunctionTypes](https://www.typescriptlang.org/tsconfig/#strictFunctionTypes)
