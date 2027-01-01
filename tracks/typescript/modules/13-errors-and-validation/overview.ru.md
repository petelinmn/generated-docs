---
title: "Ошибки и валидация данных"
lang: ru
track: typescript
kind: module
doc: overview
slug: 13-errors-and-validation
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Ошибки и валидация данных

🌐 **Русский** · [English](overview.en.md)

> Обработка ошибок и проверка данных в TypeScript: `unknown` в `catch`, собственные классы ошибок, тип `Result`, защитники типов и проверка на границах (Zod).

## Коротко

В JavaScript бросить можно что угодно, поэтому в строгом режиме переменная в `catch` имеет тип `unknown`: сначала проверьте её (`instanceof Error`), потом используйте. Типы TypeScript существуют только при компиляции, поэтому данные из внешнего мира (JSON, переменные окружения, ответы API) нужно **проверять во время выполнения** на границе системы: вручную (защитник типа `v is T`, функция-утверждение `asserts v is T`) или схемой (см. [Zod](../../libraries/zod/overview.ru.md)). Ожидаемые ошибки можно возвращать значением — типом `Result<T, E>`, — а неожиданные — бросать. Предыдущий модуль — [12 · Типы для асинхронного кода](../12-async-types/overview.ru.md), следующий — [14 · Тестирование: vitest](../14-testing-vitest/overview.ru.md).

## Ключевые идеи

- `catch (e)` даёт `e: unknown` (опция `useUnknownInCatchVariables` входит в `strict`); аннотировать можно только `unknown` или `any`.
- `JSON.parse` возвращает `any`: присвойте результат `unknown` и проверьте.
- Собственный класс наследует `Error`, задаёт `name` и принимает `cause`.
- Защитник `v is T` сужает тип в ветке; функция-утверждение `asserts v is T` — после вызова.
- Объединение с дискриминантом `{ ok: true; value } | { ok: false; error }` делает ошибку частью типа.
- `assertNever(x: never)` превращает необработанный вариант в ошибку компиляции.
- Схема Zod даёт и проверку во время выполнения, и тип (`z.infer`).

## Минимальный пример

```ts
import { z } from "zod";

const User = z.object({ id: z.number(), name: z.string().min(1) });
type User = z.infer<typeof User>;

const r = User.safeParse(JSON.parse('{"id":1,"name":""}'));
if (!r.success) console.log(r.error.issues.map((i) => i.path.join(".") + ": " + i.message));

const u: User = User.parse({ id: 1, name: "Ann" });
console.log(u.name);
```

```text
[ 'name: Too small: expected string to have >=1 characters' ]
Ann
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Данные из JSON, сети, файла, `process.env` | проверка на границе: схема или защитник типа |
| Ожидаемая ошибка (неверный ввод) | `Result` или исключение с понятным типом |
| Ошибка программиста, невозможное состояние | исключение (`throw`) |
| Освобождение ресурса при ошибке | `try/finally` или `using` |
| Несколько параллельных операций | `Promise.allSettled` / `Promise.any` |

- ❌ Не приводите внешние данные через `as User`: проверки при этом нет.
- ❌ Не бросайте строки и объекты без `Error`: у них нет стека.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `unknown` в `catch`, собственные ошибки, `finally`, `JSON.parse`, защитники типов |
| [2. Продвинутая теория](advanced.ru.md) | функции-утверждения, `Result`, `assertNever`, `allSettled`, `using` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 13-errors-and-validation level 5` |
| 6. Тесты | пока не создан — `/learn typescript 13-errors-and-validation level 6` |

## Связанные материалы

- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [12 · Типы для асинхронного кода](../12-async-types/overview.ru.md)
- [14 · Тестирование: vitest](../14-testing-vitest/overview.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)
- [14 · Тестирование: vitest](../14-testing-vitest/overview.ru.md)
- [21 · TypeScript в продакшене](../21-typescript-in-production/overview.ru.md) — миграция с JavaScript, строгость, проектирование API
- [Проверенная конфигурация](../../recipes/validated-config/overview.ru.md) — переменные окружения и схема
- [10 · TypeScript (Vue)](../../../vue/modules/10-typescript/overview.ru.md)
