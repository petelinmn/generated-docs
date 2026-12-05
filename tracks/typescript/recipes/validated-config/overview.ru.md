---
title: "Проверенная конфигурация"
lang: ru
track: typescript
kind: recipe
doc: overview
slug: validated-config
part: 2
levels: [1, 2, 3, 4]
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Проверенная конфигурация

🌐 **Русский** · [English](overview.en.md)

> Рецепт: прочитать конфигурацию из переменных окружения один раз при запуске, проверить её схемой zod и дальше работать с типизированным неизменяемым объектом; при ошибке приложение падает сразу с понятным сообщением.

## Коротко

Переменные окружения — строки без типа, и опечатка в имени или значении проявляется глубоко в работе приложения. Решение: описать конфигурацию схемой [zod](../../libraries/zod/overview.ru.md), разобрать `process.env` при старте и использовать только полученный объект. Тип `Config` выводится из схемы, значения приведены (`PORT` — число), значения по умолчанию заданы, а неверная конфигурация останавливает запуск с перечнем всех проблем. Рецепт опирается на [модуль 13](../../modules/13-errors-and-validation/overview.ru.md).

## Ключевые идеи

- Одна схема — единственный источник правды и для проверки, и для типа.
- Разбор один раз при запуске; остальной код получает готовый объект.
- `z.coerce` приводит строки к числам; `default` задаёт значения по умолчанию.
- Сообщение об ошибке перечисляет все проблемы сразу.
- Секреты не попадают в логи.
- Пустая строка — не то же самое, что «не задано».
- Файл `.env` читает Node.js: `node --env-file=.env`.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Сервис с несколькими переменными | схема и один разбор при старте |
| Скрипт с одним параметром | `process.env.X ?? "default"` |
| Секреты | переменные окружения или менеджер секретов; не в репозитории |
| Конфигурация меняется на лету | отдельный механизм, не разовое чтение |

- ❌ Не читайте `process.env` по всему коду: типов нет, ошибки поздние.
- ❌ Не выводите конфигурацию в лог целиком: там секреты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема, тип, разбор, ошибки, `.env` |
| [2. Продвинутая теория](advanced.ru.md) | версия для продакшена, пустые переменные, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript validated-config level 5` |
| 6. Тесты | пока не создан — `/learn typescript validated-config level 6` |

## Связанные материалы

- [zod](../../libraries/zod/overview.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)
- [Типизированный API-клиент](../typed-api-client/overview.ru.md) — следующий рецепт
