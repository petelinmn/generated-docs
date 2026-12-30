---
title: "Доступ и безопасность: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Доступ и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-resolvers/overview.ru.md) · **Время:** ~4 ч

## О чём этот модуль

Почта покупателя «Лавки чая» видна только ему. А друзья друзей друзей — запрос из трёх строк, который может положить сервер.

К концу модуля читатель защищает поле и отклоняет слишком глубокий запрос.

## Модель

Пропуск на проходной и замки на кабинетах: вход подтверждает, кто вы, а каждая дверь — что вам можно.

```mermaid
flowchart LR
  R["request"] --> A["authentication: who"] --> V["validation: depth, cost"] --> E["execution"] --> F["field checks: allowed?"]
```

## Основные понятия

**Аутентификация** — кто это.

**Авторизация** — что ему можно.

**Глубина запроса** — сколько уровней вложенных полей.

**Стоимость** — оценка работы с учётом размеров списков.

**Правило проверки** — функция, смотрящая на дерево запроса до выполнения.

## Подготовка

Нужны Node.js и пакет `graphql`:

```bash
npm init -y
npm install graphql@17
```

## Лимит глубины и права на поле

```js
import { buildSchema, parse, validate, specifiedRules, GraphQLError, Kind, graphql } from 'graphql';

const schema = buildSchema(`
  type User { name: String! email: String friends: [User!]! }
  type Query { me: User! }
`);

function depthLimit(max) {
  return context => ({
    OperationDefinition(node) {
      const depth = n => !n.selectionSet ? 0
        : Math.max(...n.selectionSet.selections.map(s => (s.kind === Kind.FIELD ? 1 : 0) + depth(s)));
      const d = depth(node);
      if (d > max) context.reportError(new GraphQLError(`query depth ${d} exceeds ${max}`, { nodes: node }));
    },
  });
}

for (const source of ['{ me { friends { name } } }', '{ me { friends { friends { friends { name } } } } }']) {
  const errors = validate(schema, parse(source), [...specifiedRules, depthLimit(4)]);
  console.log(errors.length ? errors.map(e => e.message).join('; ') : 'ok');
}

const me = {
  name: 'Ann',
  email: (args, context) => {
    if (context.viewer !== 'Ann') throw new GraphQLError('not allowed', { extensions: { code: 'FORBIDDEN' } });
    return 'ann@tea.example';
  },
  friends: [],
};

for (const viewer of ['Ann', 'Bob']) {
  const result = await graphql({ schema, source: '{ me { name email } }', rootValue: { me }, contextValue: { viewer } });
  console.log(viewer, JSON.stringify(result));
}

const probe = await graphql({ schema, source: '{ me { emali } }', rootValue: { me } });
console.log(probe.errors[0].message);
```

```text
ok
query depth 5 exceeds 4
Ann {"data":{"me":{"name":"Ann","email":"ann@tea.example"}}}
Bob {"errors":[{"message":"not allowed","locations":[{"line":1,"column":13}],"path":["me","email"],"extensions":{"code":"FORBIDDEN"}}],"data":{"me":{"name":"Ann","email":null}}}
Cannot query field "emali" on type "User". Did you mean "email"?
```

Разбор:

- Первый запрос имеет глубину 3 и проходит, второй — 5 и отклонён на этапе проверки: ни один резолвер не вызывался.
- Пользователь приходит в `context`. Поле `email` само решает, можно ли его отдать. Боб получил имя, а на месте почты — `null` и ошибку с кодом `FORBIDDEN`.
- Последняя строка: сервер подсказал правильное имя поля по опечатке. Подсказки помогают разработчику и заодно тому, кто изучает скрытую схему.

Это правило упрощено: оно считает поля и встроенные фрагменты, но не раскрывает именованные фрагменты `...Name`. Настоящему серверу нужна готовая библиотека или полный обход.

## Где проверять права

К одному объекту ведёт много путей: `me`, `user(id)`, `order.customer`, `review.author`. Проверка только в `Query.user` оставит остальные открытыми. Поэтому правило живёт в слое данных или на самом типе.

## Когда использовать

| Защита | От чего |
|---|---|
| предел глубины | рекурсивные запросы |
| предел стоимости и `first` | огромные списки |
| предел алиасов и операций | умножение в одном запросе |
| тайм-аут и размер тела | долгие и гигантские запросы |
| доверенные запросы | всё, кроме заранее одобренного |

## Попробуйте сами

<details>
<summary>Поднимите предел до 5.</summary>

Второй запрос пройдёт проверку.

</details>

<details>
<summary>Объявите <code>email: String!</code> и запросите от Боба.</summary>

<code>me</code> тоже non-null, поэтому пропадёт вся <code>data</code>.

</details>

<details>
<summary>Повторите <code>friends</code> десятью алиасами.</summary>

Глубина та же, а работы в десять раз больше: предел глубины этого не видит.

</details>

## Ошибки новичка

- ❌ Проверять права только в корневых полях.
- ❌ Считать, что отключённая интроспекция скрывает API.
- ❌ Ограничивать только число HTTP-запросов.
- ❌ Отдавать тексты внутренних ошибок.

## Итоги

- Права — рядом с данными.
- Стоимость ограничивают до выполнения.
- Защита в несколько слоёв.

**Дальше:** как отправлять клиенту обновления — [модуль 08](../08-subscriptions/overview.ru.md).

## Связанные материалы

- [Identity](../../../identity/overview.ru.md), [безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Learn: Authorization](https://graphql.org/learn/authorization/)
- [Learn: Security](https://graphql.org/learn/security/)
- [OWASP GraphQL Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/GraphQL_Cheat_Sheet.html)
