---
title: "Ошибки и валидация данных: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-24
---

# Ошибки и валидация данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15; пример с Zod — на zod 4.6.7.

## О чём этот модуль

Типы существуют только при компиляции, а данные приходят во время выполнения: JSON из запроса, поля формы, ответ чужого сервиса. Компилятор не может проверить, что в пришедшем объекте действительно есть число, где ожидается число. Эту проверку пишет программист — вручную или схемой. Модуль показывает, как принимать данные снаружи (`unknown` → проверка → тип) и как оформлять ошибки. Сквозной пример — проверка тела запроса на создание заказа. Использует `unknown` и сужение ([модуль 02](../02-basic-types/basics.ru.md), [модуль 05](../05-unions-and-narrowing/basics.ru.md)), классы ошибок ([модуль 07](../07-classes/basics.ru.md)) и типизацию `catch` из [модуля 12](../12-async-types/basics.ru.md); ошибки JavaScript описаны в [отдельном модуле](../../../javascript/modules/14-errors-and-debugging/basics.ru.md).

К концу модуля читатель умеет:

- обрабатывать значение в `catch` как `unknown` и приводить его к `Error`;
- создавать собственные ошибки с данными и причиной `cause`;
- проверять внешние данные: защитники типов `v is T`;
- описывать правила схемой Zod и получать тип через `z.infer`;
- объяснять, почему приведение `as` не заменяет проверку.

## unknown в catch

Бросить можно любое значение, поэтому тип переменной `catch` — `unknown`. Обращаться к `e.message` напрямую нельзя:

```ts
try {
  JSON.parse("{");
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(4,15): error TS18046: 'e' is of type 'unknown'.
```

Аннотация допускает только `unknown` и `any`:

```ts
try { throw 1; } catch (e: string) { }
```

```text
snippet.ts(1,28): error TS1196: Catch clause variable type annotation must be 'any' or 'unknown' if specified.
```

Типичное решение — функция-нормализатор:

```ts
function toError(e: unknown): Error {
  if (e instanceof Error) return e;
  return new Error(typeof e === "string" ? e : JSON.stringify(e));
}

try {
  throw "plain string";
} catch (e) {
  console.log(toError(e).message);
}
try {
  throw { code: 7 };
} catch (e) {
  console.log(toError(e).message);
}
```

```text
plain string
{"code":7}
```

## Собственные ошибки

Класс ошибки наследует `Error`, задаёт `name` и может нести дополнительные данные. Параметр `cause` сохраняет исходную причину:

```ts
class HttpError extends Error {
  constructor(readonly status: number, message: string, options?: ErrorOptions) {
    super(message, options);
    this.name = "HttpError";
  }
}

try {
  try {
    throw new TypeError("socket closed");
  } catch (e) {
    throw new HttpError(502, "upstream failed", { cause: e });
  }
} catch (e) {
  if (e instanceof HttpError) {
    console.log(e.name, e.status, e.message);
    console.log(e.cause instanceof TypeError, (e.cause as Error).message);
  }
}
```

```text
HttpError 502 upstream failed
true socket closed
```

## try / finally

Блок `finally` выполняется всегда — и после `return`, и после исключения:

```ts
function f(): number {
  try { return 1; } finally { console.log("cleanup"); }
}
console.log(f());
```

```text
cleanup
1
```

## Проверка данных из внешнего мира

`JSON.parse` возвращает `any`, и опечатка в имени поля остаётся незамеченной. Присвойте результат `unknown`, и компилятор потребует проверку:

```ts
const data = JSON.parse('{"name":"Ann"}');       // any: the typo below is not caught
const typed: unknown = JSON.parse('{"name":"Ann"}');
console.log(data.nme);
console.log(typed.name);
```

```text
snippet.ts(4,13): error TS18046: 'typed' is of type 'unknown'.
```

## Защитники типов

Функция с возвращаемым типом `v is T` сужает тип в ветке `if`:

```ts
interface User { id: number; name: string }

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}

const raw: unknown = JSON.parse('{"id":1,"name":"Ann"}');
if (isUser(raw)) console.log(raw.name.toUpperCase());
```

```text
ANN
```

## Схема Zod

Схема проверяет данные во время выполнения и выводит тип; подробности — в [материале по Zod](../../libraries/zod/overview.ru.md). Пример в начале обзора показывает `safeParse` и `parse`.

## Аналогия: пропускной пункт

Граница программы — пропускной пункт. Внутри все говорят на одном языке типов, а на входе стоит охранник: он вскрывает пакет (`unknown`), сверяет документы по списку и либо пропускает с пропуском нужного образца (тип), либо возвращает с перечнем замечаний. Приведение `as` — это охранник, который подписывает пропуск, не глядя в пакет: бумага в порядке, а содержимое неизвестно.

```mermaid
flowchart LR
    T[JSON text] --> P[readBody: JSON.parse]
    P -->|SyntaxError| E1[ValidationError with cause]
    P --> U[unknown]
    U --> V{parseOrder / schema}
    V -->|issues| E2[ValidationError with issues]
    V -->|ok| O[OrderInput]
```

## Сценарий: проверка тела запроса

`readBody` разбирает JSON и превращает `SyntaxError` в `ValidationError` с исходной причиной в `cause`. `parseOrder` проверяет `unknown` вручную и собирает все замечания сразу. Те же правила записаны схемой Zod; тип `Order` выводится из неё. Пакет `zod` 4.6.7 установлен в проект. Файл `validate.ts` проходит `tsc --strict` и запускается напрямую:

```ts
import { z } from "zod";

interface OrderInput {
  sku: string;
  qty: number;
  email?: string;
}

class ValidationError extends Error {
  readonly issues: string[];

  constructor(issues: string[], options?: ErrorOptions) {
    super(`invalid order: ${issues.join("; ")}`, options);
    this.name = "ValidationError";
    this.issues = issues;
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null && !Array.isArray(value);
}

// hand-written validation: collect all problems, return a typed value
function parseOrder(raw: unknown): OrderInput {
  if (!isRecord(raw)) throw new ValidationError(["body must be an object"]);
  const issues: string[] = [];
  if (typeof raw.sku !== "string" || raw.sku === "") issues.push("sku must be a non-empty string");
  if (typeof raw.qty !== "number" || !Number.isInteger(raw.qty) || raw.qty < 1) {
    issues.push("qty must be a positive integer");
  }
  if (raw.email !== undefined && (typeof raw.email !== "string" || !raw.email.includes("@"))) {
    issues.push("email must look like an address");
  }
  if (issues.length > 0) throw new ValidationError(issues);
  return raw as unknown as OrderInput;
}

// the same rules as a schema; the type is derived from it
const OrderSchema = z.object({
  sku: z.string().min(1),
  qty: z.number().int().min(1),
  email: z.email().optional(),
});
type Order = z.infer<typeof OrderSchema>;

function toError(e: unknown): Error {
  return e instanceof Error ? e : new Error(String(e));
}

function readBody(text: string): unknown {
  try {
    return JSON.parse(text);
  } catch (e) {
    throw new ValidationError(["body is not valid JSON"], { cause: toError(e) });
  }
}

const bodies = [
  '{"sku":"M-1","qty":2,"email":"ann@example.com"}',
  '{"sku":"","qty":0,"email":"nope"}',
  "[1, 2]",
  "{broken",
];

for (const text of bodies) {
  try {
    const order = parseOrder(readBody(text));
    console.log("ok:", order);
  } catch (e) {
    if (e instanceof ValidationError) {
      console.log(e.name, e.issues, e.cause instanceof SyntaxError ? "(cause: SyntaxError)" : "");
    } else {
      throw e;
    }
  }
}

const checked = OrderSchema.safeParse(JSON.parse(bodies[1]!));
if (!checked.success) {
  console.log(checked.error.issues.map((i) => `${i.path.join(".")}: ${i.message}`));
}
const good: Order = OrderSchema.parse(JSON.parse(bodies[0]!));
console.log(good.qty + 1);
```

```text
ok: { sku: 'M-1', qty: 2, email: 'ann@example.com' }
ValidationError [
  'sku must be a non-empty string',
  'qty must be a positive integer',
  'email must look like an address'
] 
ValidationError [ 'body must be an object' ] 
ValidationError [ 'body is not valid JSON' ] (cause: SyntaxError)
[
  'sku: Too small: expected string to have >=1 characters',
  'qty: Too small: expected number to be >=1',
  'email: Invalid email address'
]
3
```

### Разбор

- `ValidationError` наследует `Error`, задаёт `name` и несёт список `issues`. Параметр `options?: ErrorOptions` передаётся в `super` — так сохраняется `cause`: в последней строке блока `bodies` видно `(cause: SyntaxError)`. Поле `issues` объявлено явно, а не через `constructor(readonly issues...)`, потому что запуск `.ts` напрямую не поддерживает свойства-параметры ([модуль 07](../07-classes/basics.ru.md)).
- `isRecord` — защитник типов: после него `raw.sku` доступно как `unknown`, и каждое поле проверяется отдельно. Вывод показывает, что тело `{"sku":"","qty":0,"email":"nope"}` дало сразу три замечания, а не только первое: клиент исправит всё за один раз. Массив `[1, 2]` отвергнут как «не объект», хотя `typeof [] === "object"`: поэтому `Array.isArray` в проверке.
- Последняя строка `parseOrder` — `return raw as unknown as OrderInput`: приведение допустимо только потому, что все поля проверены выше. Это слабое место ручной проверки: если убрать проверку `qty`, код останется рабочим для компилятора, а в `OrderInput` окажется строка (см. «Попробуйте сами»). Схема этого слабого места не имеет: тип выводится из самой проверки.
- `OrderSchema` описывает те же правила декларативно; `z.infer<typeof OrderSchema>` даёт тип `Order`, поэтому интерфейс и проверка не расходятся. `safeParse` возвращает объект с флагом `success` и список замечаний (три строки с путём и сообщением), `parse` бросает `ZodError` при ошибке и возвращает готовый `Order` при успехе (`good.qty + 1` печатает `3`). Сообщения Zod — библиотечные; своё формулирование задаётся аргументами проверок.
- В цикле `for` ошибки не-`ValidationError` пробрасываются дальше (`throw e`): перехватывать нужно только ожидаемое, иначе настоящая ошибка программиста будет принята за ошибку данных.

## Когда что использовать

| Подход | Плюсы | Минусы | Когда |
|---|---|---|---|
| `as Type` | коротко | проверки нет | только после проверки или для доверенных данных |
| защитник `v is T` | без зависимостей, любая логика | дублирует тип, можно ошибиться | небольшие формы |
| схема (Zod и др.) | тип выводится, замечания по полям | зависимость, время работы | границы API, конфиги |
| классы-валидаторы | декораторы, привычны из Java/C# | рефлексия, зависимость от стиля | в сочетании с фреймворками |
| JSON Schema + валидатор | язык-независимо | типы нужно генерировать | общий контракт для нескольких языков |

Сравнение: в C# и Java типы проверяются при десериализации (ошибка при несовпадении типа поля), в Python валидацию делают Pydantic и подобные ([FastAPI](../../../python/modules/19-web-fastapi/basics.ru.md)). В TypeScript встроенной проверки нет: `JSON.parse` возвращает `any`, и данные нужно проверять явно. Подробнее о библиотеке — в материале [Zod](../../libraries/zod/overview.ru.md), а об уязвимостях из-за непроверенного ввода — в треке [безопасность приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Уберите из `parseOrder` проверку `qty` и передайте тело `{"sku":"a","qty":"5"}`. Что получится в `order.qty + 1`?
2. Выполните `throw "text"` в `try` и проверьте в `catch` значение `e instanceof Error`.
3. Вызовите `OrderSchema.parse({ qty: "5" })` внутри `try`. Что поймает `catch` и является ли это `Error`?

<details>
<summary>Ответы</summary>

1. Получится строка `"51"`: компилятор считает `qty` числом (ему сказали `as OrderInput`), а во время выполнения это строка `"5"`, и `+` склеивает. Приведение `as` ничего не проверяет.
2. `false`: брошена строка, а не объект ошибки. Поэтому в `catch` нужен нормализатор вроде `toError`, который оборачивает любое значение в `Error`.
3. Будет поймано исключение `ZodError`: проверка `e instanceof z.ZodError` и `e instanceof Error` даёт `true`, `name` — `ZodError`. Для `safeParse` исключения нет: возвращается `{ success: false, error }`.

</details>

## Итоги

- Типы не проверяют данные из внешнего мира: `JSON.parse` возвращает `any`, а `catch` — `unknown`.
- Внешние данные принимают как `unknown` и проверяют защитниками типов или схемой.
- Собственные ошибки наследуют `Error`, задают `name`, несут данные и `cause`.
- Схема Zod даёт проверку и тип из одного описания, поэтому они не расходятся.
- Перехватывать нужно только ожидаемые ошибки; остальные пробрасываются.

**Дальше:** схемы и проверки живут в проекте рядом с тестами: как проверять такое поведение автоматически, в том числе ошибки, — в модуле [«Тестирование с Vitest»](../14-testing-vitest/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [MDN: Error](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error)
- [MDN: try...catch](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/try...catch)
