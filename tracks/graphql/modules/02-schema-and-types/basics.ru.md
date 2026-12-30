---
title: "Схема и типы: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Схема и типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-graphql-basics/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В «Лавке чая» продают не только чай, но и посуду. У чая есть вес и происхождение, у чашки — объём, а поиск должен находить и то и другое.

К концу модуля читатель описывает такие данные типами и понимает, что произойдёт, если обещанное значение не нашлось.

## Модель

Анкета с обязательными и необязательными графами. Пустая необязательная графа допустима; пустая обязательная делает негодной всю анкету, а если анкета была обязательным приложением — то и всю папку.

```mermaid
flowchart TB
  I["interface Item: id, name"] --> T["type Tea: grams, origin"]
  I --> C["type Cup: volumeMl"]
  U["union SearchResult"] -.-> T
  U -.-> C
```

## Основные понятия

**Скаляр** — неделимое значение: `Int`, `Float`, `String`, `Boolean`, `ID`.

**Enum** — значение из перечня.

**Объектный тип** — набор полей.

**Interface** — набор полей, который обязаны иметь реализующие типы.

**Union** — «один из типов», без общих полей.

**Фрагмент по типу** `... on Tea` — поля, выбираемые только для этого типа.

**Nullability** — может ли значение быть `null`.

## Подготовка

Нужны Node.js и пакет `graphql` — эталонная реализация на JavaScript:

```bash
npm init -y
npm install graphql@17
```

## Все виды типов в одной схеме

```js
import { buildSchema, graphql, printSchema } from 'graphql';

const schema = buildSchema(`
  enum Unit { GRAM PIECE }

  interface Item { id: ID! name: String! }

  type Tea implements Item { id: ID! name: String! origin: String grams: Int! unit: Unit! }
  type Cup implements Item { id: ID! name: String! volumeMl: Int! }

  union SearchResult = Tea | Cup

  type Query {
    items: [Item!]!
    search(text: String!): [SearchResult!]!
    broken: [String!]!
    partly: [String]!
  }
`);

const data = [
  { __typename: 'Tea', id: '1', name: 'Sencha', grams: 100, unit: 'GRAM' },
  { __typename: 'Cup', id: '2', name: 'Sencha cup', volumeMl: 200 },
];

const rootValue = {
  items: () => data,
  search: ({ text }) => data.filter(d => d.name.includes(text)),
  broken: () => ['a', null],
  partly: () => ['a', null],
};

async function run(source) {
  console.log(JSON.stringify(await graphql({ schema, source, rootValue }), null, 2));
}

await run(`{
  items { __typename name ... on Tea { grams unit origin } ... on Cup { volumeMl } }
}`);
await run(`{ search(text: "cup") { ... on Cup { name } ... on Tea { name } } }`);
await run(`{ partly }`);
await run(`{ broken }`);
```

```text
{
  "data": {
    "items": [
      {
        "__typename": "Tea",
        "name": "Sencha",
        "grams": 100,
        "unit": "GRAM",
        "origin": null
      },
      {
        "__typename": "Cup",
        "name": "Sencha cup",
        "volumeMl": 200
      }
    ]
  }
}
{
  "data": {
    "search": [
      {
        "name": "Sencha cup"
      }
    ]
  }
}
{
  "data": {
    "partly": [
      "a",
      null
    ]
  }
}
{
  "errors": [
    {
      "message": "Cannot return null for non-nullable field Query.broken.",
      "locations": [
        {
          "line": 1,
          "column": 3
        }
      ],
      "path": [
        "broken",
        1
      ]
    }
  ],
  "data": null
}
```

### Интерфейс и union

`items` возвращает `Item`, поэтому `name` можно выбрать сразу, а поля конкретных типов — только внутри `... on`. `__typename` сообщает клиенту, какой объект пришёл. Сервер узнаёт тип по свойству `__typename` в данных.

У `union` общих полей нет, поэтому даже `name` во втором запросе приходится выбирать в каждой ветке.

### Списки и null

Восклицательный знак стоит в двух местах и значит разное:

| Запись | Список может быть `null` | Элемент может быть `null` |
|---|---|---|
| `[String]` | да | да |
| `[String]!` | нет | да |
| `[String!]` | да | нет |
| `[String!]!` | нет | нет |

Поле `partly: [String]!` вернуло `["a", null]` без ошибок. Поле `broken: [String!]!` получило те же данные и ответило ошибкой, причём вместо списка — `"data": null`.

### Почему пропало всё

`null` там, где он запрещён, не может остаться на месте. GraphQL заменяет на `null` ближайшего предка, которому это разрешено: элемент → список → поле. В примере все они обязательные, поэтому `null` дошёл до корня. В пути ошибки `["broken", 1]` указан виновный элемент.

Отсюда правило проектирования: `!` — это обещание, за невыполнение которого клиент теряет и соседние данные. Поля, зависящие от другого сервиса или от прав доступа, обычно оставляют необязательными.

## Когда использовать

| Задача | Средство |
|---|---|
| фиксированный набор значений | `enum` |
| разные типы с общими полями | `interface` |
| разные типы без общего | `union` |
| значение особого формата (дата, деньги) | свой скаляр |
| произвольный JSON | избегать: теряются проверка и выбор полей |

## Попробуйте сами

<details>
<summary>Уберите <code>... on Cup</code> из первого запроса.</summary>

Чашка придёт только с <code>__typename</code> и <code>name</code>.

</details>

<details>
<summary>Выберите <code>name</code> прямо в <code>search</code>, без <code>... on</code>.</summary>

Ошибка проверки: у union нет полей, кроме <code>__typename</code>.

</details>

<details>
<summary>Замените тип <code>broken</code> на <code>[String!]</code>.</summary>

<code>null</code> остановится на списке: <code>data.broken</code> станет <code>null</code>, остальные поля сохранятся.

</details>

## Ошибки новичка

- ❌ `!` на всём подряд.
- ❌ Строка вместо `enum`.
- ❌ Один тип с кучей необязательных полей «на все случаи».
- ❌ Тот же тип для входа и выхода: входные типы — отдельные (`input`).

## Итоги

- Типы — это договор.
- `!` управляет и ошибками.
- Interface и union выбираются по общности полей.

**Дальше:** как передавать аргументы и изменять данные — [модуль 03](../03-queries-and-mutations/overview.ru.md).

## Связанные материалы

- [TypeScript](../../../typescript/overview.ru.md), [gRPC и Protobuf](../../../grpc-and-protobuf/overview.ru.md)

## Источники

- [Learn: Schema and types](https://graphql.org/learn/schema/)
- [Spec: Handling Execution Errors](https://spec.graphql.org/September2025/#sec-Handling-Execution-Errors)
