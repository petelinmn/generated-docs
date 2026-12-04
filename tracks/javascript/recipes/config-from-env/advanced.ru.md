---
title: "Конфигурация из окружения: для продакшена"
lang: ru
track: javascript
kind: recipe
doc: advanced
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Конфигурация из окружения: для продакшена

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Готовое к продакшену решение. Опирается на [минимальное](basics.ru.md). Примеры запускались на Node.js 24.15, zod 4.6.7.

## Схема на zod

```js
import { z } from "zod";

const Env = z.object({
  NODE_ENV: z.enum(["development", "test", "production"]).default("development"),
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  DEBUG: z.stringbool().default(false),
  DATABASE_URL: z.url(),
  API_KEY: z.string().min(8),
});

export function loadConfig(env = process.env) {
  const r = Env.safeParse(env);
  if (!r.success) {
    const lines = r.error.issues.map((i) => `  ${i.path.join(".")}: ${i.message}`);
    throw new Error("Invalid configuration:\n" + lines.join("\n"));
  }
  const e = r.data;
  return Object.freeze({ env: e.NODE_ENV, port: e.PORT, debug: e.DEBUG, dbUrl: e.DATABASE_URL, apiKey: e.API_KEY });
}

console.log(loadConfig({ DATABASE_URL: "postgres://localhost/app", API_KEY: "s3cret-key", PORT: "8080", DEBUG: "yes" }));
try {
  loadConfig({ PORT: "99999", API_KEY: "short" });
} catch (e) {
  console.log(e.message);
}
```

```text
{
  env: 'development',
  port: 8080,
  debug: true,
  dbUrl: 'postgres://localhost/app',
  apiKey: 's3cret-key'
}
Invalid configuration:
  PORT: Too big: expected number to be <=65535
  DATABASE_URL: Invalid input: expected string, received undefined
  API_KEY: Too small: expected string to have >=8 characters
```

Схема описывает каждую настройку: тип, диапазон, значение по умолчанию. `z.coerce.number()` приводит строку к числу, `z.stringbool()` понимает `true/false/yes/no/1/0`. При ошибке приложение сообщает **все** проблемы сразу и не стартует. Результат замораживается (`Object.freeze`) и передаётся в приложение единственным объектом.

## Файлы env

```console
$ node --env-file=.env app.mjs
8080 from-the-file
```

Начиная с Node.js 20.6 файл `.env` читается флагом `--env-file`; `--env-file-if-exists` не падает, если файла нет. Ту же загрузку делает `process.loadEnvFile`, а `util.parseEnv` только разбирает текст:

```js
import { parseEnv } from "node:util";
import { readFileSync, writeFileSync } from "node:fs";

writeFileSync(".env", "PORT=8080\nNAME=\"quoted value\"\n# comment\nEMPTY=\n");
console.log(parseEnv(readFileSync(".env", "utf8")));

process.env.PORT = "9000";
process.loadEnvFile(".env");              // existing variables are not overwritten
console.log(process.env.PORT, process.env.NAME);

try {
  process.loadEnvFile("missing.env");
} catch (e) {
  console.log(e.code);
}
```

```text
{ EMPTY: '', NAME: 'quoted value', PORT: '8080' }
9000 quoted value
ENOENT
```

Приоритет: **уже заданная переменная окружения главнее файла**:

```console
$ PORT=9000 node --env-file=.env app.mjs
9000
```

Правила: `.env` — для разработки, он в `.gitignore`; в репозитории лежит `.env.example` с именами без значений; в продакшене переменные задаёт среда запуска (контейнер, оркестратор).

## Секреты

```js
const config = { port: 8080, apiKey: "sk-live-1234567890", dbUrl: "postgres://user:pass@localhost/app" };

const mask = (s) => (s.length <= 4 ? "****" : s.slice(0, 2) + "***" + s.slice(-2));
const safe = (c) => ({
  ...c,
  apiKey: mask(c.apiKey),
  dbUrl: c.dbUrl.replace(/\/\/([^:]+):[^@]+@/, "//$1:***@"),
});
console.log(safe(config));
console.log(JSON.stringify(config).includes("sk-live"));
```

```text
{
  port: 8080,
  apiKey: 'sk***90',
  dbUrl: 'postgres://user:***@localhost/app'
}
true
```

Не логируйте объект конфигурации целиком: маскируйте ключи и пароли в строках подключения. Секреты не должны попадать в репозиторий, образ и аргументы командной строки (они видны в списке процессов).

## Тесты

Функция `loadConfig(env)` принимает окружение параметром, поэтому тесты не трогают `process.env`:

```js
import { test } from "node:test";
import assert from "node:assert/strict";
import { z } from "zod";

const Env = z.object({ PORT: z.coerce.number().int().default(3000), API_KEY: z.string().min(8) });
const loadConfig = (env) => Env.parse(env);

test("defaults apply", () => {
  assert.equal(loadConfig({ API_KEY: "12345678" }).PORT, 3000);
});
test("strings are coerced", () => {
  assert.equal(loadConfig({ PORT: "8080", API_KEY: "12345678" }).PORT, 8080);
});
test("a short key is rejected", () => {
  assert.throws(() => loadConfig({ API_KEY: "short" }));
});
```

Запуск встроенным раннером:

```console
$ node --test config.test.mjs
✔ defaults apply
✔ strings are coerced
✔ a short key is rejected
ℹ tests 3
ℹ pass 3
ℹ fail 0
```

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)
- [15 · Тестирование](../../modules/15-testing/overview.ru.md)

## Источники

- [Node.js: Command-line options (--env-file)](https://nodejs.org/api/cli.html#--env-fileconfig)
- [Node.js: process.loadEnvFile](https://nodejs.org/api/process.html#processloadenvfilepath)
- [Node.js: util.parseEnv](https://nodejs.org/api/util.html#utilparseenvcontent)
- [Zod: Defining schemas](https://zod.dev/api)
