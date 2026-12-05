---
title: "Типы для асинхронного кода"
lang: ru
track: typescript
kind: module
doc: overview
slug: 12-async-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типы для асинхронного кода

🌐 **Русский** · [English](overview.en.md)

> Типы для промисов и `async`/`await`: как компилятор выводит `Promise<T>`, что делает `await` с типом и как писать обобщённые асинхронные функции.

## Коротко

Асинхронный код в TypeScript строится на одном дженерике: `Promise<T>` — «значение типа `T`, которое появится позже». `async`-функция всегда возвращает `Promise`, `await` снимает обёртку, а комбинаторы `Promise.all`, `race`, `allSettled` сохраняют типы элементов. Компилятор ловит забытый `await`, неверный тип результата и необработанный `unknown` в `catch`, но не ловит промис, брошенный «в пустоту». Модуль опирается на промисы из [JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md): здесь только типы.

## Ключевые идеи

- Тип результата `async`-функции — `Promise<T>`; аннотация должна быть именно `Promise<...>`, а не `T`.
- `await` превращает `Promise<T>` в `T`; тип этой операции описывает служебный тип `Awaited<T>`.
- `new Promise<T>(...)` без аргумента типа даёт `Promise<unknown>`.
- `Promise.all` на кортеже сохраняет типы позиций: `[number, string]`, а не `(number | string)[]`.
- `allSettled` возвращает размеченное объединение `PromiseSettledResult<T>`, которое сужается по `status`.
- В `catch` переменная имеет тип `unknown` (режим `strict`), поэтому ошибку нужно сузить.
- Асинхронные итераторы описываются типами `AsyncIterable<T>` и `AsyncGenerator<T, TReturn, TNext>` и перебираются через `for await`.
- Компилятор не следит за «плавающими» промисами: для этого нужен линтер.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Результат асинхронной операции | `Promise<T>` и `async`/`await` |
| Несколько независимых операций | `Promise.all` с кортежем |
| Нужен результат каждой, даже ошибочной | `Promise.allSettled` и сужение по `status` |
| Поток значений во времени | `AsyncGenerator<T>` и `for await` |
| Обёртка над колбэчным API | `new Promise<T>(...)` с явным `T` |

- ❌ Не аннотируйте `async`-функцию типом `T` вместо `Promise<T>`: это ошибка компиляции.
- ❌ Не полагайтесь на компилятор в поиске «забытых» промисов: ошибку даст только условие или обращение к свойству.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Promise<T>`, `async`/`await`, ошибки в `catch`, `Promise.all` |
| [2. Продвинутая теория](advanced.ru.md) | `allSettled` и сужение, обобщённые async-функции, `Awaited`, плавающие промисы, асинхронные итераторы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 12-async-types level 5` |
| 6. Тесты | пока не создан — `/learn typescript 12-async-types level 6` |

## Связанные материалы

- Пререквизиты: [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md), [06 · Дженерики](../06-generics/overview.ru.md), [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)
- Дальше: [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md), [09 · Служебные типы](../09-utility-types/overview.ru.md) (`Awaited`, `ReturnType`)
- Аналоги: [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)
- [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)
- [Типизированный API-клиент](../../recipes/typed-api-client/overview.ru.md) — `fetch`, таймаут и схема ответа
