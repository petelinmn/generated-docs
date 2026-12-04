---
title: "Конфигурация из окружения: минимальное решение"
lang: ru
track: javascript
kind: recipe
doc: basics
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Конфигурация из окружения: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное рабочее решение. Примеры запускались на Node.js 24.15.

## Переменные окружения — это строки

```js
// every value in process.env is a string or undefined
const raw = { PORT: "8080", DEBUG: "false" };
console.log(typeof raw.PORT, raw.PORT + 1);
console.log(Boolean(raw.DEBUG), raw.DEBUG === "true");

const port = Number(raw.PORT ?? 3000);
const debug = raw.DEBUG === "true";
console.log({ port, debug });
console.log(Number("abc"), Number(""));
```

```text
string 80801
true false
{ port: 8080, debug: false }
NaN 0
```

`process.env.PORT` — строка `"8080"`; `"8080" + 1` даст `"80801"`. Флаг `"false"` — непустая строка, поэтому `Boolean("false")` равен `true`. Приводите типы явно: `Number(...)`, сравнение `=== "true"`.

## Значения по умолчанию

```js
function loadConfig(env = process.env) {
  return {
    port: Number(env.PORT ?? 3000),
    debug: (env.DEBUG ?? "false") === "true",
    dbUrl: env.DATABASE_URL ?? "sqlite:./dev.db",
  };
}

console.log(loadConfig({}));
console.log(loadConfig({ PORT: "8080", DEBUG: "true" }));
console.log(loadConfig({ PORT: "oops" }));      // NaN slips through silently
```

```text
{ port: 3000, debug: false, dbUrl: 'sqlite:./dev.db' }
{ port: 8080, debug: true, dbUrl: 'sqlite:./dev.db' }
{ port: NaN, debug: false, dbUrl: 'sqlite:./dev.db' }
```

Функция `loadConfig(env = process.env)` принимает окружение параметром и возвращает объект настроек. Для умолчаний используйте `??` (подставляет значение только вместо `undefined`/`null`), а не `||`.

```js
// typical traps: the strings "0" and "false" are truthy, the number 0 is not
const env = { RETRIES: "0", FEATURE: "false" };
console.log(env.RETRIES || 5);                // "0": a non-empty string, nothing is replaced (and it is still a string)
console.log(Number(env.RETRIES) || 5);        // the number 0 is falsy: the value 0 is lost
console.log(Number(env.RETRIES ?? 5));        // 0: correct, the default applies only to a missing value
console.log(env.FEATURE ? "on" : "off");      // "false" is truthy
```

```text
0
5
0
on
```

Слабое место этого решения — `PORT=oops` превращается в `NaN` без единой ошибки. Это исправляет проверка схемой на следующем уровне.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)
- Аналоги: [Python: управление конфигурацией](../../../python/recipes/config-management/overview.ru.md)

## Источники

- [Node.js: process.env](https://nodejs.org/api/process.html#processenv)
- [The Twelve-Factor App: Config](https://12factor.net/config)
