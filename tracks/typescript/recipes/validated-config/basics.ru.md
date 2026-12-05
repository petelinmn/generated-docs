---
title: "Проверенная конфигурация: базовая теория"
lang: ru
track: typescript
kind: recipe
doc: basics
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Проверенная конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код запущен на zod 4.6.7, TypeScript 7.0.2 (`strict`) и Node.js 24.15.

## Схема, тип и разбор

Схема описывает переменные, `z.infer` даёт тип, `parse` проверяет и возвращает объект. `PORT` приходит строкой — `z.coerce.number()` приводит её; `DATABASE_URL` обязательна и должна быть URL:

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  NODE_ENV: z.enum(["development", "production", "test"]).default("development"),
  DATABASE_URL: z.url(),
});

export type Config = z.infer<typeof Env>;

export function loadConfig(env: Record<string, string | undefined>): Config {
  return Env.parse(env);
}

console.log(loadConfig({ DATABASE_URL: "postgres://db.example/app" }));
console.log(loadConfig({ DATABASE_URL: "postgres://db.example/app", PORT: "8080", NODE_ENV: "production" }));
```

```text
{
  PORT: 3000,
  NODE_ENV: 'development',
  DATABASE_URL: 'postgres://db.example/app'
}
{
  PORT: 8080,
  NODE_ENV: 'production',
  DATABASE_URL: 'postgres://db.example/app'
}
```

## Ошибки

Неверное значение даёт `ZodError` со списком проблем: путь поля и сообщение. Обратите внимание, что отсутствующая `DATABASE_URL` тоже названа:

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  DATABASE_URL: z.url(),
});

try {
  Env.parse({ PORT: "99999" });
} catch (e) {
  if (e instanceof z.ZodError) {
    for (const i of e.issues) console.log(i.path.join("."), "-", i.message);
  }
}
```

```text
PORT - Too big: expected number to be <=65535
DATABASE_URL - Invalid input: expected string, received undefined
```

## Загрузка из файла .env

Node.js умеет читать `.env` сам, флагом `--env-file`; значения попадают в `process.env`. Файл `.env` в репозиторий не добавляют (см. `.gitignore`).

`.env`:

```text
PORT=4000
DATABASE_URL=postgres://db.example/app
```

`app.ts`:

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number(),
  DATABASE_URL: z.url(),
});

console.log(Env.parse(process.env));
```

```console
$ node --env-file=.env app.ts
{ PORT: 4000, DATABASE_URL: 'postgres://db.example/app' }
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [zod](../../libraries/zod/overview.ru.md)

## Источники

- [Zod: Basic usage](https://zod.dev/basics)
- [Node.js: --env-file](https://nodejs.org/api/cli.html#--env-fileconfig)
- [Zod: Coercion](https://zod.dev/api?id=coercion)
