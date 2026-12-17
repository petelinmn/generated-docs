---
title: "Окружение и инструменты"
lang: ru
track: javascript
kind: module
doc: overview
slug: 01-environment
part: 1
levels: [1, 2, 3, 4, 5]
tags: [nodejs, npm, package-json, esm, commonjs, repl, node-test, env-file]
versions: "Node.js 24.15 LTS, npm 11.12"
status: draft
updated: 2026-12-17
---

# Окружение и инструменты

🌐 **Русский** · [English](overview.en.md)

## Коротко

JavaScript можно запускать в браузере и в **Node.js** — рантайме, построенном на движке V8. Для первых шагов нужен только Node.js: он запускает файлы (`node файл.js`), выполняет выражения из командной строки (`node -p`, `node -e`) и содержит интерактивную консоль (REPL). Вместе с Node.js ставится менеджер пакетов **npm**, а проект описывает файл `package.json`. Его поле `"type"` решает, как Node.js читает `.js`-файлы: как модули ES (`"module"`) или как CommonJS (`"commonjs"`).

## Ключевые идеи

- **`node файл.js` запускает программу;** `node -p "выражение"` печатает результат, `node -e "код"` выполняет код, `node` без аргументов открывает REPL.
- **Аргументы командной строки лежат в `process.argv`:** первые два элемента — путь к Node.js и к скрипту, дальше ваши.
- **`package.json` — паспорт проекта:** имя, версия, скрипты, зависимости и `"type"`.
- **Два модульных формата: ESM и CommonJS.** В ESM нет `require`, но есть `import`, `import.meta` и `await` на верхнем уровне. Расширения `.mjs` и `.cjs` фиксируют формат независимо от `"type"`.
- **ESM работает в строгом режиме,** CommonJS по умолчанию — в нестрогом (например, присваивание необъявленной переменной).
- **В Node.js 24 есть встроенный тестовый раннер** (`node --test`, модуль `node:test`), поддержка `.env` (`--env-file`) и запуск скриптов (`node --run`).
- **Браузерных глобальных объектов нет:** `window` и `document` отсутствуют, а `globalThis` и `process` есть.

## Минимальный пример

```js
// hello.js
console.log('Hello,', process.argv[2] ?? 'world');
```

```text
$ node hello.js Ada
Hello, Ada
$ node -p "1 + 1"
2
```

## Когда применять, а когда нет

| Задача | Инструмент |
|---|---|
| Проверить выражение | `node -p "..."` или REPL |
| Запустить скрипт | `node файл.js` |
| Запустить тесты | `node --test` / `npm test` |
| Подключить стороннюю библиотеку | `npm install <пакет>` |
| Работа с DOM, `window` | браузер ([модуль 17 дорожной карты](../17-browser-dom-and-events/overview.ru.md)) |

- ❌ Не ставьте глобально пакеты, нужные проекту: фиксируйте их в `package.json`.
- ❌ Не пишите новый код на CommonJS без причины: стандарт — модули ES.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск кода, REPL, аргументы, `package.json`, ESM и CommonJS, скрипты, `--env-file`, `node --test` |
| [2. Продвинутая теория](advanced.ru.md) | различия ESM и CommonJS, строгий режим, глобальные объекты Node.js, импорт JSON, коды возврата, версии Node.js |
| [3. Экспертная теория](expert.ru.md) | справочник флагов и полей, обёртка модуля CommonJS, разрешение путей, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | ещё не создан — `/learn javascript 01-environment level 6` |

## Связанные материалы

- Дальше: [02 · Типы и значения](../02-types-and-values/overview.ru.md)
- Модули подробно: модуль 09 · Модули (в дорожной карте [трека](../../overview.ru.md))
- Тестирование подробно: модуль 15 · Тестирование (в дорожной карте [трека](../../overview.ru.md))
- Аналоги в других треках: [Python: окружение](../../../python/modules/01-environment/overview.ru.md) — uv и venv; [C#: платформа .NET](../../../csharp/overview.ru.md)
- TypeScript поверх этого окружения: [TypeScript](../../../typescript/overview.ru.md)
- Дальше: [TypeScript 01 · Окружение и инструменты](../../../typescript/modules/01-environment/overview.ru.md)
