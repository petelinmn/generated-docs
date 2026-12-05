---
title: "TypeScript в продакшене"
lang: ru
track: typescript
kind: module
doc: overview
slug: 21-typescript-in-production
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript в продакшене

🌐 **Русский** · [English](overview.en.md)

> Как перевести проект с JavaScript на TypeScript постепенно, как включать строгие проверки по одной и как проектировать типы публичного API так, чтобы ими было удобно и безопасно пользоваться.

## Коротко

Переход на TypeScript не требует остановить разработку. Опции `allowJs` и `checkJs` позволяют держать `.js` и `.ts` в одном проекте и включать проверку файл за файлом: комментарием `// @ts-check` или JSDoc-аннотациями. Строгость наращивают постепенно: сначала `noImplicitAny`, затем `strictNullChecks`, затем остальные флаги семейства `strict`. Директива `@ts-expect-error` помогает фиксировать известные проблемы, не пряча новые. На границе системы (JSON, ввод пользователя, сеть) данные считают `unknown` и проверяют. Подробнее про проверку — [модуль 13](../13-errors-and-validation/overview.ru.md); про настройку проекта — [модуль 08](../08-modules-and-tsconfig/overview.ru.md); про скорость — [модуль 20](../20-compiler-performance/overview.ru.md).

## Ключевые идеи

- Миграция постепенная: `allowJs` + `checkJs` или `// @ts-check` по файлам.
- JSDoc даёт типы в `.js` без переименования.
- `strict` включают по одному флагу, фиксируя число ошибок.
- `@ts-expect-error` лучше `@ts-ignore`: сообщает, когда подавление стало ненужным.
- Данные с границы — `unknown` плюс проверка.
- В публичном API: явные типы, объединения вместо флагов, брендированные типы для идентификаторов.
- Не используйте `any` как «временное» решение без плана его убрать.

## Минимальный пример

`src/total.js`:

```js
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}
```

При `checkJs: true` проверяется и JavaScript:

```console
$ npx tsc -p .   # allowJs, checkJs: true
src/total.js(1,23): error TS7006: Parameter 'items' implicitly has an 'any' type.
src/total.js(2,24): error TS7006: Parameter 's' implicitly has an 'any' type.
src/total.js(2,27): error TS7006: Parameter 'i' implicitly has an 'any' type.
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Большая кодовая база на JS | `allowJs`, затем `@ts-check` по файлам |
| Небольшой новый модуль | сразу `.ts` |
| Библиотека для разных потребителей | явные типы публичного API |
| Данные с внешней границы | `unknown` + проверка |

- ❌ Не переписывайте всё одним коммитом: ошибки утонут в шуме.
- ❌ Не подавляйте ошибки `@ts-ignore` без комментария причины.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `allowJs`, `checkJs`, JSDoc, постепенное включение `strict` |
| [2. Продвинутая теория](advanced.ru.md) | директивы подавления, `unknown` на границе, проектирование API: бренды, объединения, перегрузки, `satisfies` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 21-typescript-in-production level 5` |
| 6. Тесты | пока не создан — `/learn typescript 21-typescript-in-production level 6` |

## Связанные материалы

- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [13 · Ошибки и валидация](../13-errors-and-validation/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)
- [type-fest (библиотека)](../../libraries/type-fest/overview.ru.md) — служебные типы и `Tagged`
