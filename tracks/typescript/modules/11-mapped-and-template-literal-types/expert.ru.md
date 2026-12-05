---
title: "Отображаемые и шаблонные литеральные типы: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Отображаемые и шаблонные литеральные типы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Пример | Замечания |
|---|---|---|
| `keyof T` | `keyof { a: 1 }` → `"a"` | для индексной сигнатуры `string \| number` |
| `typeof x` | `typeof config` | значение → тип |
| `T[K]` | `User["name"]` | индексированный доступ |
| `T[number]` | `Roles[number]` | элемент массива/кортежа |
| `{ [K in U]: X }` | отображаемый тип | `U` — любое объединение ключей |
| `-?`, `+?`, `-readonly`, `+readonly` | модификаторы | |
| `as` | `[K in keyof T as \`get${K}\`]` | переименование/фильтрация |
| `` `${A}${B}` `` | шаблонный тип | произведение объединений |
| `` `${number}` ``, `` `${string}` `` | классы строк | `bigint`, `boolean` тоже допустимы |
| `infer` в шаблоне | `` S extends `${infer H}.${infer T}` `` | разбор строк |
| `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` | регистр | intrinsic |
| `satisfies` | проверка без расширения | см. модуль 17 |

## Внутреннее устройство

Отображаемый тип вычисляется отложенно: при подстановке параметра компилятор раскрывает `keyof T` в объединение ключей и создаёт свойство для каждого. Для «гомоморфных» отображений (по `keyof T` с `T` — параметром типа) компилятор копирует модификаторы свойств и распространяет отображение на элементы массивов и кортежей. Шаблонные литеральные типы раскрываются в объединение строк (декартово произведение); при превышении предела числа членов возникает ошибка. Сопоставление с шаблоном в условных типах идёт слева направо: каждый `infer` между литеральными разделителями жадно или лениво захватывает подстроку по правилам сопоставления шаблонов.

## Подвохи

- **Взрыв объединений:** произведение двух объединений по 1000 членов даёт 1 000 000 — ошибка.
- **Ключи-символы и числа:** `keyof` включает `symbol`, а `keyof` для индексной сигнатуры `string` — `string | number`.
- **`as` с `string & K`:** без `string &` для `Capitalize<K>` будет ошибка, потому что `K` может быть `symbol`.
- **Отображение по объединению литералов не сохраняет модификаторы** (негомоморфное):

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Copy<T> = { [K in keyof T]: T[K] };
type A = Copy<string[]>;                         // a homomorphic mapping over an array stays an array
type B = Copy<[number, string]>;                 // and a tuple stays a tuple
type _1 = Expect<Equal<A, string[]>>;
type _2 = Expect<Equal<B, [number, string]>>;

type KeyMap = { [K in "a" | "b"]: number };      // not homomorphic: a union of literals
type _3 = Expect<Equal<KeyMap, { a: number; b: number }>>;
console.log("ok");
```

```text
ok
```

- **`Object.keys`/`entries` возвращают `string`**, а не `keyof T`: тип ключей приходится задавать вручную.
- **Рекурсивные отображаемые типы** (`DeepPartial`) дороги и ограничены глубиной.

## Компромиссы и альтернативы

- **Отображаемые типы или перечисление свойств вручную:** автоматические типы не расходятся с исходным, но менее читаемы.
- **Шаблонные типы или перечисления:** для небольшого набора проще написать объединение литералов явно.
- **Библиотеки:** type-fest содержит проверенные реализации.

## Вопросы с собеседований

<details><summary>1. Что возвращает `keyof T`?</summary>

Объединение имён свойств `T` как литеральных типов (для индексной сигнатуры `string` — `string | number`).

→ [основы](basics.ru.md#keyof-и-индексированный-доступ)

</details>

<details><summary>2. Чем `typeof` в типах отличается от `typeof` в выражениях?</summary>

В позиции типа `typeof x` берёт статический тип значения `x`; в выражении возвращает строку времени выполнения.

→ [основы](basics.ru.md#typeof-и-as-const)

</details>

<details><summary>3. Что такое отображаемый тип?</summary>

Тип вида `{ [K in keyof T]: X }`, который обходит ключи и строит новые свойства.

→ [основы](basics.ru.md#отображаемые-типы)

</details>

<details><summary>4. Как снять `readonly` и `?` с типа?</summary>

Модификаторами `-readonly` и `-?` в отображении.

→ [основы](basics.ru.md#модификаторы)

</details>

<details><summary>5. Что делает `as` в отображаемом типе?</summary>

Переименовывает ключ (например, `` `get${Capitalize<K>}` ``) или исключает его, если результат `never`.

→ [продвинутая теория](advanced.ru.md#переименование-и-фильтрация-ключей-через-as)

</details>

<details><summary>6. Что такое шаблонный литеральный тип?</summary>

Строковый тип с подстановками: `` `${A}-${B}` ``; для объединений даёт произведение.

→ [основы](basics.ru.md#шаблонные-литеральные-типы)

</details>

<details><summary>7. Как типизировать параметры маршрута из строки пути?</summary>

Рекурсивным условным типом с `infer` в шаблоне, который собирает имена после `:`; обработчик получает `Record<Names, string>`.

→ [продвинутая теория](advanced.ru.md#типы-маршрутов)

</details>

<details><summary>8. Что такое гомоморфное отображение?</summary>

Отображение по `keyof T`: сохраняет модификаторы свойств и работает с массивами и кортежами.

→ [продвинутая теория](advanced.ru.md#гомоморфные-отображения)

</details>

<details><summary>9. Зачем `string & K` в `Capitalize<string & K>`?</summary>

`K` из `keyof T` может быть `symbol` или `number`; пересечение оставляет только строковые ключи.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. В чём опасность шаблонных типов с объединениями?</summary>

Декартово произведение быстро растёт; при слишком большом числе членов возникает ошибка и компиляция замедляется.

→ [продвинутая теория](advanced.ru.md#взрыв-объединений-и-символы)

</details>

<details><summary>11. Как получить тип элемента массива-константы?</summary>

`as const` и `(typeof arr)[number]`.

→ [основы](basics.ru.md#typeof-и-as-const)

</details>

<details><summary>12. Почему `Object.keys(obj)` возвращает `string[]`, а не `(keyof T)[]`?</summary>

Объект может иметь дополнительные свойства во время выполнения; безопасный тип ключа задают приведением вручную.

→ [экспертная теория](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)

## Источники

- [TypeScript Handbook: Keyof Type Operator](https://www.typescriptlang.org/docs/handbook/2/keyof-types.html)
- [TypeScript Handbook: Mapped Types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
