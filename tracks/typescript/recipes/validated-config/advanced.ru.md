---
title: "Проверенная конфигурация: продвинутая теория"
lang: ru
track: typescript
kind: recipe
doc: advanced
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Проверенная конфигурация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## Версия для продакшена

Что добавляется к минимальному варианту: единое сообщение со всеми проблемами, неизменяемый результат, маскирование секретов. Функция принимает объект окружения параметром, поэтому её просто проверять в тестах (см. [модуль 14](../../modules/14-testing-vitest/overview.ru.md)):

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  DATABASE_URL: z.url(),
  API_KEY: z.string().min(8),
});

export type Config = Readonly<z.infer<typeof Env>>;

export function loadConfig(env: Record<string, string | undefined>): Config {
  const r = Env.safeParse(env);
  if (!r.success) {
    const lines = r.error.issues.map((i) => `  ${i.path.join(".")}: ${i.message}`);
    throw new Error(`Invalid configuration:\n${lines.join("\n")}`);
  }
  return Object.freeze(r.data);
}

// A secret must never reach the logs
export const describe = (c: Config): string => `port=${c.PORT} db=${new URL(c.DATABASE_URL).host} key=***`;

try {
  loadConfig({ PORT: "x", API_KEY: "short" });
} catch (e) {
  console.log((e as Error).message);
}

const cfg = loadConfig({ DATABASE_URL: "postgres://user:pw@db.example/app", API_KEY: "0123456789" });
console.log(describe(cfg));
console.log(Object.isFrozen(cfg));
```

```text
Invalid configuration:
  PORT: Invalid input: expected number, received NaN
  DATABASE_URL: Invalid input: expected string, received undefined
  API_KEY: Too small: expected string to have >=8 characters
port=3000 db=db.example key=***
true
```

## Подводный камень: пустая строка

Переменная с пустым значением (`PORT=`) приходит как `""`, а не как «не задана». `z.coerce.number()` превращает `""` в `0`, и значение по умолчанию не применяется:

```ts
import { z } from "zod";

// Environment variables are always strings; an empty value is not "unset"
const Env = z.object({ PORT: z.coerce.number().default(3000) });

console.log(Env.parse({}));
console.log(Env.parse({ PORT: "" }));
```

```text
{ PORT: 3000 }
{ PORT: 0 }
```

Поэтому либо добавляют проверку (`.min(1)`), либо заранее убирают пустые значения из окружения.

## Частые ошибки

- **Читать `process.env` напрямую по всему коду:** нет типов и единой проверки.
- **`z.coerce.boolean()` для флагов:** любая непустая строка, включая `"false"`, даст `true`; для флагов пишут явное преобразование.
- **Логировать конфигурацию целиком:** в логах окажутся секреты.
- **Загружать `.env` в продакшене вместо настоящих переменных:** файл с секретами в образе — риск.

> ⚠️ Проверить: поведение `z.coerce.boolean()` и обработка `"false"` — по документации zod 4; в этом рецепте не запускалось.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [14 · Тестирование: vitest](../../modules/14-testing-vitest/overview.ru.md)

## Источники

- [Zod: Error handling](https://zod.dev/error-formatting)
- [Zod: Coercion](https://zod.dev/api?id=coercion)
- [The Twelve-Factor App: Config](https://12factor.net/config)
