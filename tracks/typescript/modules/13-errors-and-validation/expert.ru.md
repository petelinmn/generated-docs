---
title: "Ошибки и валидация данных: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Ошибки и валидация данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15, zod 4.6.7.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `catch (e)` | перехват | `e: unknown` при `useUnknownInCatchVariables` (входит в `strict`) |
| `catch (e: unknown)` или `catch (e: any)` | аннотация | другие типы — ошибка TS1196 |
| `class E extends Error` | своя ошибка | задайте `name`; принимайте `ErrorOptions` |
| `new Error(msg, { cause })` | цепочка причин | `cause` имеет тип `unknown` |
| `v is T` | защитник типа | сужает в ветке |
| `asserts v is T` | утверждение | вызываемое имя — с явной аннотацией |
| `never` | исчерпывающая проверка | `assertNever(x: never)` |
| `Promise.allSettled` | все результаты | `reason: any` |
| `Promise.any` | первый успех | `AggregateError` при отказе всех |
| `using`, `Symbol.dispose` | освобождение | `lib: esnext.disposable` |
| `try … finally` | гарантированное выполнение | выполняется и после `return` |

## Внутреннее устройство

Типы стираются при компиляции, поэтому `v is T` и `asserts v is T` — лишь обещание программиста: компилятор доверяет телу функции и не проверяет его соответствие объявленному типу. Если защитник написан неверно, сужение даст ложную уверенность. `catch` без аннотации получает `unknown` из флага `useUnknownInCatchVariables`. Объявление `using` по смыслу эквивалентно `try/finally`, в котором `[Symbol.dispose]()` вызывается в порядке, обратном объявлению.

> ⚠️ Проверить: тип переменной `catch` без `strict` (`any`) и порядок вызова `[Symbol.dispose]()` нескольких `using` — по документации TypeScript, запуском не проверено.

## Подвохи

- **Неверный защитник типа не ловится компилятором:** он скомпилируется, а во время выполнения сужение окажется ложным:

```ts
interface User { id: number; name: string }
function isUser(v: unknown): v is User {
  return true;                              // wrong, but the compiler does not notice
}

const raw: unknown = JSON.parse('{"id":"oops"}');
if (isUser(raw)) console.log(raw.name.toUpperCase());
```

```text
snippet.ts:7
if (isUser(raw)) console.log(raw.name.toUpperCase());
                                      ^

TypeError: Cannot read properties of undefined (reading 'toUpperCase')

Node.js v24.15.0
```

- **`JSON.parse` возвращает `any`** — любое обращение к полям проходит проверку (см. пример в базовой теории).
- **Утверждение через `const`-псевдоним** — ошибка TS2775 (см. продвинутую теорию).
- **`finally` с `return`** перекрывает возвращаемое значение из `try`:

```ts
function f(): number {
  try {
    return 1;
  } finally {
    return 2;                      // overrides the value from try
  }
}
console.log(f());
```

```text
2
```

- **`instanceof Error` не работает между контекстами** (например, между окнами браузера или `vm`): объект ошибки из другого контекста не пройдёт проверку. Надёжнее сочетать `instanceof` с проверкой структуры.
- **`allSettled` не отклоняется:** ошибки приходят как данные, их легко не проверить.
- **Свойство `cause` типизировано как `unknown`**, его нужно сужать перед использованием.

## Компромиссы и альтернативы

- **Исключения или `Result`:** исключения лаконичны и всплывают сами, но не видны в сигнатуре; `Result` явен, но требует проверки на каждом шаге и не охватывает ошибки программиста.
- **Ручной защитник или схема:** защитник не требует зависимостей, схема описывает структуру один раз и даёт тип (см. [Zod](../../libraries/zod/overview.ru.md)).
- **Библиотеки:** type-fest и ts-pattern помогают с типами и сопоставлением, но не заменяют проверку данных.

## Вопросы с собеседований

<details><summary>1. Почему в `catch` переменная имеет тип `unknown`?</summary>

Бросить можно любое значение; `unknown` заставляет проверить тип перед использованием (опция `useUnknownInCatchVariables` из `strict`).

→ [основы](basics.ru.md#unknown-в-catch)

</details>

<details><summary>2. Какие аннотации допустимы у переменной `catch`?</summary>

Только `unknown` и `any`; другие типы — ошибка TS1196.

→ [основы](basics.ru.md#unknown-в-catch)

</details>

<details><summary>3. Для чего параметр `cause`?</summary>

Сохраняет исходную причину при перебрасывании ошибки; доступен как `error.cause` типа `unknown`.

→ [основы](basics.ru.md#собственные-ошибки)

</details>

<details><summary>4. Что возвращает `JSON.parse` и почему это опасно?</summary>

`any`: компилятор не проверяет обращения к полям, опечатки остаются незамеченными. Присвойте результат `unknown` и проверьте.

→ [основы](basics.ru.md#проверка-данных-из-внешнего-мира)

</details>

<details><summary>5. Чем защитник типа `v is T` отличается от `asserts v is T`?</summary>

Защитник возвращает boolean и сужает в ветке `if`; утверждение бросает при неудаче и сужает после вызова.

→ [продвинутая теория](advanced.ru.md#функции-утверждения)

</details>

<details><summary>6. Почему утверждение через `const check = assertString` не работает?</summary>

Для функций-утверждений нужно, чтобы вызываемое имя имело явную аннотацию типа (ошибка TS2775).

→ [продвинутая теория](advanced.ru.md#функции-утверждения)

</details>

<details><summary>7. Как проверить в `switch`, что обработаны все варианты?</summary>

В `default` вызвать `assertNever(x: never)`: необработанный вариант не присваивается `never`, и возникает ошибка компиляции.

→ [продвинутая теория](advanced.ru.md#исчерпывающая-проверка-через-never)

</details>

<details><summary>8. Когда использовать `Result`, а когда исключение?</summary>

`Result` — для ожидаемых ошибок, видимых в сигнатуре; исключения — для ошибок программиста и невозможных состояний.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>9. Чем `Promise.allSettled` отличается от `Promise.all`?</summary>

`allSettled` дожидается всех и возвращает статус каждого, не отклоняясь; `all` отклоняется при первой ошибке.

→ [продвинутая теория](advanced.ru.md#несколько-асинхронных-операций)

</details>

<details><summary>10. Что делает `using`?</summary>

Вызывает `[Symbol.dispose]()` при выходе из блока, в том числе при исключении (нужен `lib: esnext.disposable`).

→ [продвинутая теория](advanced.ru.md#освобождение-ресурсов-using)

</details>

<details><summary>11. Почему неверный защитник типа опасен?</summary>

Компилятор доверяет `v is T` и не проверяет тело: `return true` скомпилируется и даст ложное сужение.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>12. Чем схема Zod лучше ручного защитника?</summary>

Описывает структуру один раз, проверяет во время выполнения и выводит тип (`z.infer`), так что тип и проверка не расходятся.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TSConfig: useUnknownInCatchVariables](https://www.typescriptlang.org/tsconfig/#useUnknownInCatchVariables)
- [MDN: Error.cause](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error/cause)
