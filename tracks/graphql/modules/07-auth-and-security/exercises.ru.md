---
title: "Упражнения: Доступ и безопасность"
lang: ru
track: graphql
kind: module
doc: exercises
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Упражнения: Доступ и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Другой предел

**Задача:** сделать предел зависящим от пользователя.

**Ожидаемый результат:** админу можно глубже.

<details><summary>Подсказка</summary>

Правило строится на запрос.

</details>

<details><summary>Решение</summary>

```js
const max = viewer === 'admin' ? 10 : 4;
validate(schema, parse(source), [...specifiedRules, depthLimit(max)]);
```

</details>

## 2. 🟡 Предел алиасов

**Задача:** отклонить больше 5 алиасов.

**Ожидаемый результат:** ошибка проверки.

<details><summary>Подсказка</summary>

Посетитель `Field`.

</details>

<details><summary>Решение</summary>

```js
const aliasLimit = max => context => {
  let count = 0;
  return {
    Field(node) {
      if (node.alias && ++count === max + 1) context.reportError(new GraphQLError(`more than ${max} aliases`));
    },
  };
};
```

</details>

## 3. 🔴 Права на тип

**Задача:** вынести проверку в функцию и применить к двум полям.

**Ожидаемый результат:** одно правило.

<details><summary>Подсказка</summary>

Обёртка резолвера.

</details>

<details><summary>Решение</summary>

```js
const ownerOnly = read => (args, context) => {
  if (context.viewer !== 'Ann') throw new GraphQLError('not allowed', { extensions: { code: 'FORBIDDEN' } });
  return read();
};

const me = { email: ownerOnly(() => 'ann@tea.example'), phone: ownerOnly(() => '+100') };
```

</details>
