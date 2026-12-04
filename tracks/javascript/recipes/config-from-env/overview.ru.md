---
title: "Рецепт: конфигурация из окружения"
lang: ru
track: javascript
kind: recipe
doc: overview
slug: config-from-env
part: 2
levels: [1, 2, 3, 4]
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Рецепт: конфигурация из окружения

🌐 **Русский** · [English](overview.en.md)

> Рецепт: надёжно прочитать настройки приложения Node.js из переменных окружения — с типами, значениями по умолчанию, проверкой при старте и без утечки секретов.

## Коротко

Настройки (порт, адрес базы, ключи) приходят из окружения и по определению строки. Рецепт показывает путь от трёх строк с `process.env` до проверки схемой на [zod](../../libraries/zod/overview.ru.md): приложение либо стартует с корректной конфигурацией, либо сразу сообщает, что не так.

## Ключевые идеи

- Переменные окружения — строки: числа и флаги приводят явно.
- `??` для значений по умолчанию, а не `||`.
- Проверка при старте со списком всех ошибок (fail fast).
- Файл `.env` — только для разработки; уже заданные переменные главнее.
- Функция `loadConfig(env)` принимает окружение параметром — легко тестировать.
- Секреты не попадают в журнал и репозиторий.

## Минимальный пример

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

## Когда применять

| Ситуация | Решение |
|---|---|
| Небольшой скрипт | три строки с `process.env` и `??` |
| Сервис с несколькими обязательными настройками | схема на zod и быстрый отказ |
| Много сред и источников | слоистая конфигурация (умолчания → файл → окружение) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное решение: чтение `process.env`, значения по умолчанию, приведение типов |
| [2. Продвинутая теория](advanced.ru.md) | готовое к продакшену: схема на zod, быстрый отказ, файлы `.env`, секреты, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn javascript recipes/config-from-env level 5` |
| 6. Тесты | пока не создан — `/learn javascript recipes/config-from-env level 6` |

## Связанные материалы

- [Zod](../../libraries/zod/overview.ru.md)
- [Pino](../../libraries/pino/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)
- Аналоги: [Python: управление конфигурацией](../../../python/recipes/config-management/overview.ru.md)
