---
title: "TypeScript в продакшене: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript в продакшене: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Средство | Что делает | Замечания |
|---|---|---|
| `allowJs` | включает `.js` в проект | без проверки, если `checkJs: false` |
| `checkJs` | проверяет все `.js` | эквивалент `// @ts-check` для всех файлов |
| `// @ts-check` | проверка одного `.js` | при `checkJs: false` |
| `// @ts-nocheck` | отключает проверку файла | при `checkJs: true` |
| `// @ts-ignore` | подавляет ошибку следующей строки | не сообщает, если подавлять нечего |
| `// @ts-expect-error` | подавляет и требует ошибку | ошибка, если её нет |
| `strict` | набор строгих флагов | включает в том числе `noImplicitAny`, `strictNullChecks` |
| `noImplicitAny` | запрещает неявный `any` | первый шаг миграции |
| `strictNullChecks` | `null` и `undefined` — отдельные типы | второй шаг |
| `noUncheckedIndexedAccess` | индексы дают `T \| undefined` | не входит в `strict` |
| `exactOptionalPropertyTypes` | `?` не равно `\| undefined` | не входит в `strict` |
| `satisfies` | проверка без расширения типа | оператор выражения |
| JSDoc-теги | `@param`, `@returns`, `@type`, `@typedef` | типы в `.js` |

> ⚠️ Проверить: полный перечень флагов, входящих в `strict` в TypeScript 7, и действие `noUncheckedIndexedAccess`/`exactOptionalPropertyTypes` — по документации TSConfig; здесь не запускалось.

## Внутреннее устройство

Файл `.js`, включённый через `allowJs`, разбирается тем же парсером, но с дополнительными правилами: типы берутся из JSDoc, а часть конструкций JavaScript выводится особым образом. Включение `checkJs` не меняет эмит: файлы остаются JavaScript. Директивы-комментарии `@ts-ignore` и `@ts-expect-error` действуют на следующую строку и обрабатываются после проверки: компилятор вычёркивает ошибки на этой строке, а для `@ts-expect-error` добавляет ошибку, если вычёркивать было нечего.

> ⚠️ Проверить: детали разбора JavaScript и вывода типов по JSDoc в TypeScript 7 — по документации; в этих материалах проверено только поведение, показанное в примерах.

## Подвохи

- **`@ts-expect-error` без ошибки сам даёт ошибку.** Проверено выше: `Unused '@ts-expect-error' directive`.
- **`@ts-ignore` не сообщает об устаревании** и может скрыть новую ошибку на той же строке.
- **Без `types: ["node"]` `console` в `.js` — ошибка.** В TypeScript 7 по умолчанию `types` пуст; для Node.js нужны `@types/node`.
- **`allowJs` без `checkJs` ничего не проверяет** — только включает файлы в проект.
- **Тип `as` не проверяет данные:** это утверждение для компилятора.
- **Бренд существует только на уровне типов:** в выполнении `UserId` остаётся обычной строкой, а валидацию нужно делать при создании.

## Компромиссы и альтернативы

- **JSDoc или `.ts`:** JSDoc не требует сборки, но менее выразителен; `.ts` — полноценный синтаксис ценой шага компиляции.
- **Постепенная миграция или переписывание:** постепенная безопаснее, но дольше держит смешанный проект.
- **Бренд или класс-обёртка:** бренд бесплатен в выполнении, класс даёт проверку при создании и методы.
- **`@ts-expect-error` или исправление:** директива — долг, фиксируйте её причину и срок.

## Вопросы с собеседований

<details><summary>1. Как постепенно мигрировать проект с JavaScript?</summary>

Включить `allowJs`, проверять файлы по одному через `// @ts-check` или `checkJs`, затем переименовывать в `.ts`.

→ [основы](basics.ru.md#постепенная-миграция)

</details>

<details><summary>2. Чем `checkJs` отличается от `// @ts-check`?</summary>

`checkJs` проверяет все `.js` проекта; `// @ts-check` — один файл.

→ [основы](basics.ru.md#проверка-javascript-checkjs-и-ts-check)

</details>

<details><summary>3. Как задать типы в `.js`?</summary>

JSDoc-комментариями: `@param`, `@returns`, `@type`; проверяются при `checkJs` или `@ts-check`.

→ [основы](basics.ru.md#типы-в-javascript-jsdoc)

</details>

<details><summary>4. С чего начать включение `strict`?</summary>

С `noImplicitAny`, затем `strictNullChecks`, затем остальные флаги, по одному, исправляя ошибки партиями.

→ [основы](basics.ru.md#включение-строгости-по-одному-флагу)

</details>

<details><summary>5. Чем `@ts-expect-error` лучше `@ts-ignore`?</summary>

Если ошибки нет, он сам становится ошибкой и напоминает убрать директиву.

→ [продвинутая теория](advanced.ru.md#директивы-подавления)

</details>

<details><summary>6. Почему данные с границы — `unknown`?</summary>

Тип `unknown` заставляет проверить значение до использования; приведение `as` только обещает.

→ [продвинутая теория](advanced.ru.md#данные-на-границе-unknown-и-проверка)

</details>

<details><summary>7. Что такое брендированный тип?</summary>

Тип вида `string & { __brand: ... }`, делающий структурно одинаковые идентификаторы несовместимыми; в выполнении это обычная строка.

→ [продвинутая теория](advanced.ru.md#брендированные-типы)

</details>

<details><summary>8. Перегрузки или обобщения?</summary>

Обобщения — когда результат зависит от типа аргумента единообразно; перегрузки — для конечного набора форм вызова.

→ [продвинутая теория](advanced.ru.md#перегрузки-или-обобщения)

</details>

<details><summary>9. Что делает `satisfies`?</summary>

Проверяет значение на соответствие типу, не расширяя выведенный тип.

→ [продвинутая теория](advanced.ru.md#satisfies)

</details>

<details><summary>10. Почему `allowJs` сам по себе ничего не проверяет?</summary>

Он только включает файлы в проект; проверка включается `checkJs` или `// @ts-check`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>11. Что даёт `// @ts-nocheck`?</summary>

Отключает проверку файла при включённом `checkJs`; полезно для временно непереведённых файлов.

→ [экспертная теория](expert.ru.md#справочник)

</details>

<details><summary>12. Когда класс-обёртка лучше бренда?</summary>

Когда нужна проверка при создании значения и методы; бренд бесплатен в выполнении, но проверки не делает.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [13 · Ошибки и валидация](../13-errors-and-validation/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)

## Источники

- [TSConfig: strict](https://www.typescriptlang.org/tsconfig/#strict)
- [TypeScript: Migrating from JavaScript](https://www.typescriptlang.org/docs/handbook/migrating-from-javascript.html)
- [TypeScript: JSDoc Reference](https://www.typescriptlang.org/docs/handbook/jsdoc-supported-types.html)
