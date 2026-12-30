---
title: "Кеширование и производительность: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Кеширование и производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модули 04–05](../04-resolvers/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Главная страница «Лавки чая» запрашивает одно и то же тысячи раз в минуту. CDN не помогает: все запросы — `POST` на один адрес.

К концу модуля читатель знает, что и где можно кешировать.

## Модель

Постоянному посетителю достаточно назвать номер заказа, а не диктовать его заново.

```mermaid
flowchart LR
  C["client cache"] --> CDN["CDN by GET + hash"] --> P["parsed document cache"] --> D["DataLoader per request"] --> R["data cache"]
```

## Основные понятия

**Persisted query** — запрос, известный серверу по хешу.

**APQ** (automatic persisted queries) — сервер запоминает запрос при первом обращении.

**Нормализованный кеш** — клиент хранит объекты по `__typename` и `id`.

**Инвалидация** — объявление данных устаревшими.

## Подготовка

Нужны Node.js и пакет `graphql`:

```bash
npm init -y
npm install graphql@17
```

## Хеш вместо текста

```js
import { buildSchema, parse, validate, execute, print, stripIgnoredCharacters } from 'graphql';
import { createHash } from 'node:crypto';

const schema = buildSchema('type Query { products: [String!]! }');
const rootValue = { products: () => ['Sencha', 'Assam'] };

const documents = new Map();
let parsed = 0;

async function handle({ hash, query }) {
  if (query && createHash('sha256').update(query).digest('hex') !== hash) return { error: 'hash mismatch' };
  let document = documents.get(hash);
  if (!document) {
    if (!query) return { error: 'PersistedQueryNotFound' };
    document = parse(query);
    parsed++;
    const errors = validate(schema, document);
    if (errors.length) return { error: errors[0].message };
    documents.set(hash, document);
  }
  return execute({ schema, document, rootValue });
}

const query = '{ products }';
const hash = createHash('sha256').update(query).digest('hex');

console.log(JSON.stringify(await handle({ hash })));
console.log(JSON.stringify(await handle({ hash, query })));
console.log(JSON.stringify(await handle({ hash })));
console.log('parsed:', parsed);
console.log(stripIgnoredCharacters('query Products {\n  products\n}'));
```

```text
{"error":"PersistedQueryNotFound"}
{"data":{"products":["Sencha","Assam"]}}
{"data":{"products":["Sencha","Assam"]}}
parsed: 1
query Products{products}
```

Разбор трёх обращений:

1. Клиент прислал только хеш, сервер запроса не знает и отвечает `PersistedQueryNotFound`.
2. Клиент повторяет с текстом; сервер проверяет, что хеш соответствует, разбирает, проверяет и запоминает.
3. Дальше хватает хеша.

`parsed: 1` — разбор и проверка выполнены один раз на три обращения. Последняя строка показывает, что лишние пробелы можно убрать и без хеша.

> ⚠️ Проверить: точный формат обмена APQ принят в Apollo и не входит в спецификацию; пример показывает идею.

Автоматическая регистрация экономит трафик, но не защищает: любой может зарегистрировать свой запрос. Чтобы выполнялись только свои, список хешей собирают при сборке клиента ([доверенные документы](../07-auth-and-security/overview.ru.md)).

## Когда использовать

| Уровень | Что экономит | Сброс |
|---|---|---|
| кеш клиента | запросы | по `id` после мутации |
| CDN (`GET` + хеш) | всё для публичных данных | по времени |
| кеш документов | разбор и проверку | по схеме |
| DataLoader | повторы внутри запроса | не нужен |
| кеш данных (Redis) | обращения к базе | самый трудный |

## Попробуйте сами

<details>
<summary>Пришлите текст с чужим хешем.</summary>

<code>hash mismatch</code>: нельзя подменить запрос под чужим ключом.

</details>

<details>
<summary>Измените пробелы в тексте запроса.</summary>

Хеш будет другим: клиент и сервер должны брать хеш одной и той же строки.

</details>

<details>
<summary>Отправьте неверный запрос с правильным хешем.</summary>

Ошибка проверки, и он не запоминается.

</details>

## Ошибки новичка

- ❌ Кешировать ответы с личными данными как публичные.
- ❌ Ключ кеша без пользователя и переменных.
- ❌ Неограниченный `Map` документов.
- ❌ Считать APQ защитой.

## Итоги

- Кеш многоуровневый.
- Хеш вместо текста сокращает трафик и позволяет `GET`.
- Личное не кешируют общим кешем.

**Дальше:** как одна схема складывается из нескольких сервисов — [модуль 10](../10-federation-and-evolution/overview.ru.md).

## Связанные материалы

- [Redis](../../../redis/overview.ru.md)

## Источники

- [Learn: Caching](https://graphql.org/learn/caching/)
- [Apollo: Automatic persisted queries](https://www.apollographql.com/docs/apollo-server/performance/apq)
- [Apollo Client: caching](https://www.apollographql.com/docs/react/caching/overview)
