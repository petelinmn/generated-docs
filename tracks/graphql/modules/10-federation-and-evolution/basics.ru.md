---
title: "Федерация и развитие: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Федерация и развитие: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-schema-and-types/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Старое мобильное приложение «Лавки чая» стоит у покупателей год и читает `Product.name`. Поле хотят переименовать. А каталог и отзывы разрабатывают две команды, которым нужен общий API.

К концу модуля читатель отличает безопасные изменения от ломающих и понимает идею федерации.

## Модель

Расширять дорогу можно, не закрывая движения; убрать полосу — только когда по ней никто не едет.

```mermaid
flowchart TB
  C["client"] --> R["router: one schema"]
  R --> P["catalogue service: Product.name"]
  R --> V["review service: Product.reviews"]
```

## Основные понятия

**Ломающее изменение** — после него существующий корректный запрос перестаёт работать или меняет смысл.

**Устаревание** (deprecation) — пометка, что поле скоро уберут.

**Subgraph** — схема одного сервиса; **supergraph** — объединённая.

**Сущность** — тип с ключом, поля которого дают разные сервисы.

**Роутер** — составляет план выполнения по сервисам.

## Подготовка

Нужны Node.js и пакет `graphql`:

```bash
npm init -y
npm install graphql@17
```

## Поиск ломающих изменений

```js
import { buildSchema, findSchemaChanges, findBreakingChanges, findDangerousChanges } from 'graphql';

const before = buildSchema(`
  type Product { id: ID! name: String! price: Float! }
  enum Status { NEW PAID }
  type Query { product(id: ID!): Product status: Status }
`);

const after = buildSchema(`
  type Product { id: ID! title: String! name: String! @deprecated(reason: "Use title") price: Float }
  enum Status { NEW PAID REFUNDED }
  type Query { product(id: ID!, locale: String!): Product status: Status }
`);

for (const c of findBreakingChanges(before, after)) console.log('BREAKING ', c.type, '-', c.description);
for (const c of findDangerousChanges(before, after)) console.log('DANGEROUS', c.type, '-', c.description);
```

```text
BREAKING  FIELD_CHANGED_KIND - Field Product.price changed type from Float! to Float.
BREAKING  REQUIRED_ARG_ADDED - A required argument Query.product(locale:) was added.
DANGEROUS VALUE_ADDED_TO_ENUM - Enum value Status.REFUNDED was added.
```

Разбор:

- `price: Float!` стал `Float`: клиент, рассчитывавший на значение, может получить `null`.
- Обязательный аргумент `locale` сломал все старые запросы `product(id:)`.
- Новое значение `REFUNDED` названо опасным: запросы работают, но клиент может не знать такого статуса.
- Добавленное поле `title` и пометка `@deprecated` у `name` в список не попали: это безопасно.

## Переименование без поломки

1. Добавить `title`, пометить `name` устаревшим.
2. Перевести свои клиенты.
3. Дождаться по метрикам, что `name` никто не запрашивает.
4. Удалить.

Третий шаг требует учёта использования полей: без него удаление — угадывание.

## Когда использовать

| Устройство | Когда |
|---|---|
| одна схема в одном сервисе | одна-две команды |
| модули внутри сервиса | растущая схема без сетевых границ |
| федерация | несколько команд с независимыми выкладками |
| BFF со своей схемой | один клиент, особые нужды |

Федерация добавляет роутер, сетевые вызовы и согласование схем: это плата за независимость команд.

## Попробуйте сами

<details>
<summary>Сделайте <code>locale</code> необязательным: <code>locale: String</code>.</summary>

Ломающее изменение исчезнет, появится опасное о новом необязательном аргументе.

</details>

<details>
<summary>Удалите поле <code>name</code> из новой схемы.</summary>

Появится ломающее изменение об удалении поля.

</details>

<details>
<summary>Сравните схемы в обратном порядке.</summary>

Список другой: удаление <code>title</code> и значения enum станет ломающим.

</details>

## Ошибки новичка

- ❌ Версии `/graphql/v2` при первой же трудности.
- ❌ Удалять устаревшее без метрик.
- ❌ Общие типы, которыми никто не владеет.
- ❌ Не проверять совместимость в CI.

## Итоги

- Схема растёт, а не версионируется.
- Ломающие изменения находит программа.
- Федерация — про команды, а не про скорость.

**Дальше:** это последний модуль трека; устройство федерации — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Learn: Schema design](https://graphql.org/learn/schema-design/)
- [graphql-js: findBreakingChanges](https://www.graphql-js.org/api-v16/utilities/)
- [Apollo Federation](https://www.apollographql.com/docs/graphos/schema-design/federated-schemas/federation)
