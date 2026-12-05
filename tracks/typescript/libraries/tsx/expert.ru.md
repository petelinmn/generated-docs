---
title: "tsx: экспертная теория"
lang: ru
track: typescript
kind: library
doc: expert
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Что | Назначение | Замечания |
|---|---|---|
| `tsx file.ts [args]` | запуск файла | проверено выше |
| `.ts`, `.mts`, `.cts` | типы файлов | `.mts` — ESM, `.cts` — CommonJS (проверено) |
| `paths` | алиасы из `tsconfig.json` | проверено; `baseUrl` в TypeScript 7 удалён |
| `enum`, `namespace` | конструкции с кодом | работают в tsx, не в `node file.ts` (проверено) |
| `node --import tsx file.ts` | загрузчик для `node` | проверено |
| `tsx watch file.ts` | перезапуск при изменении | интерактивный режим |
| `--tsconfig <путь>` | другой файл конфигурации | |
| проверка типов | не выполняется | `tsc --noEmit` |

> ⚠️ Проверить: `tsx watch`, флаг `--tsconfig` и остальные опции CLI — по документации tsx; в этих материалах они не запускались.

## Внутреннее устройство

tsx использует esbuild для преобразования исходников на лету и подключается к Node.js через хуки загрузки модулей. Результаты преобразования кэшируются.

> ⚠️ Проверить: устройство кэша и версия esbuild внутри tsx 4.23 — по документации и исходникам tsx; не проверялись.

## Подвохи

- **Запускается код с ошибками типов:** проверено в основах (`typeof n` печатается при `n: number = "..."`).
- **`enum` не работает в `node file.ts`:** проверено выше, это ошибка встроенного стирания типов.
- **`paths` без `baseUrl`:** пути относительны к `tsconfig.json`.
- **Расширение определяет систему модулей:** `.cts` — без `import`/`export`, с `require`.
- **Нужна ли сборка?** Для продакшена — решение за вами; tsx добавляет загрузчик и время старта.

## Компромиссы и альтернативы

- **tsx или `node file.ts`:** встроенный вариант без зависимостей, но без `enum` и `namespace`.
- **tsx или сборка (`tsc`, esbuild):** tsx проще для скриптов; сборка — для публикации и продакшена (см. [модуль 16](../../modules/16-build-and-monorepos/overview.ru.md)).
- **tsx или `ts-node`:** обе — запуск без сборки; сравнение скорости и совместимости с ESM не проверялось.

> ⚠️ Проверить: сравнение с `ts-node` по скорости и поддержке ESM.

## Вопросы с собеседований

<details><summary>1. Что делает tsx?</summary>

Запускает `.ts` напрямую: стирает типы (через esbuild) и поддерживает ESM, CommonJS и `paths`.

→ [основы](basics.ru.md#запуск-файла)

</details>

<details><summary>2. Проверяет ли tsx типы?</summary>

Нет: код с ошибками типов запускается; проверку делает `tsc --noEmit`.

→ [основы](basics.ru.md#типы-не-проверяются)

</details>

<details><summary>3. Как tsx выбирает систему модулей?</summary>

По расширению и `package.json`: `.mts` — ESM, `.cts` — CommonJS.

→ [основы](basics.ru.md#esm-и-commonjs)

</details>

<details><summary>4. Как передать аргументы скрипту?</summary>

После имени файла: они попадают в `process.argv.slice(2)`.

→ [основы](basics.ru.md#аргументы-командной-строки)

</details>

<details><summary>5. Работают ли алиасы `paths`?</summary>

Да, tsx разрешает их; в TypeScript 7 без `baseUrl` пути пишут относительно `tsconfig.json`.

→ [продвинутая теория](advanced.ru.md#пути-из-tsconfig)

</details>

<details><summary>6. Почему `enum` не запускается в `node file.ts`?</summary>

Встроенное стирание типов не генерирует код; `enum` даёт ошибку, а tsx её обходит.

→ [продвинутая теория](advanced.ru.md#enum-tsx-и-встроенное-стирание-типов-nodejs)

</details>

<details><summary>7. Как подключить tsx к `node`?</summary>

`node --import tsx file.ts`.

→ [продвинутая теория](advanced.ru.md#подключение-к-node---import)

</details>

<details><summary>8. Что использовать вместо `enum`?</summary>

Объект `as const` и тип из его значений.

→ [продвинутая теория](advanced.ru.md#частые-ошибки)

</details>

<details><summary>9. Подходит ли tsx для продакшена?</summary>

Решение за вами: он добавляет загрузчик и время старта; для публикации обычно собирают JavaScript.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда лучше `node file.ts`?</summary>

Для простых файлов без `enum` и `namespace`, когда зависимость не нужна.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../../modules/08-modules-and-tsconfig/overview.ru.md)
- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)

## Источники

- [tsx: Getting started](https://tsx.is/getting-started)
- [tsx: Node.js enhancement](https://tsx.is/node)
- [Node.js: Running TypeScript natively](https://nodejs.org/api/typescript.html)
