---
title: "TypeScript в продакшене: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript в продакшене: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на TypeScript 7.0.2 и Node.js 24.15 с `strict`, `module: nodenext`, `lib: ["es2023"]` и `types: ["node"]`, если не сказано иное.

## Постепенная миграция

План: (1) разрешить JavaScript в проекте, (2) включить проверку для отдельных файлов, (3) переименовывать файлы в `.ts` по мере готовности. Сначала — `allowJs`:

```jsonc
// tsconfig.json
{
  "compilerOptions": {
    "allowJs": true,
    "checkJs": false,
    "noEmit": true
  },
  "include": ["src"]
}
```

С `allowJs: true` и `checkJs: false` JavaScript входит в проект, но не проверяется:

`src/total.js`:

```js
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}
```

```console
$ npx tsc -p .   # allowJs, checkJs: false
(no output)
```

## Проверка JavaScript: checkJs и @ts-check

Опция `checkJs: true` проверяет все `.js` файлы проекта сразу. Для постепенного перехода удобнее комментарий `// @ts-check` в начале файла: проверяется только он.

```console
$ npx tsc -p .   # checkJs: false; only a.js has // @ts-check
src/a.js(3,1): error TS2322: Type 'string' is not assignable to type 'number'.
```

Обратное средство — `// @ts-nocheck`: отключает проверку файла при включённом `checkJs`:

```console
$ npx tsc -p .   # checkJs: true; c.js has // @ts-nocheck
src/d.js(2,1): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Типы в JavaScript: JSDoc

Типы можно задавать JSDoc-комментариями, не меняя расширения файла. Тогда ошибка в вызове находится так же, как в `.ts`:

`src/total.js`:

```js
/**
 * @param {{ price: number }[]} items
 * @returns {number}
 */
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}

total([{ price: "10" }]);
```

```console
$ npx tsc -p .
src/total.js(9,10): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Включение строгости по одному флагу

Флаг `strict` — это набор проверок. В существующем проекте их включают по одному и исправляют ошибки партиями. Параметр без типа при `strict: false` допустим; при `noImplicitAny` — нет:

`src/impl.ts`:

```ts
export function double(x) {
  return x * 2;
}
```

```console
$ npx tsc -p .   # strict: false
(no output)
```

```console
$ npx tsc -p .   # strict: false, noImplicitAny: true
src/impl.ts(1,24): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

Так же ведёт себя `strictNullChecks`:

`src/nulls.ts`:

```ts
export function len(s: string | null): number {
  return s.length;
}
```

```console
$ npx tsc -p .   # strict: false
(no output)
```

```console
$ npx tsc -p .   # strictNullChecks: true
src/nulls.ts(2,10): error TS18047: 's' is possibly 'null'.
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [13 · Ошибки и валидация](../13-errors-and-validation/overview.ru.md)

## Источники

- [TypeScript: Migrating from JavaScript](https://www.typescriptlang.org/docs/handbook/migrating-from-javascript.html)
- [TSConfig: allowJs](https://www.typescriptlang.org/tsconfig/#allowJs)
- [TSConfig: checkJs](https://www.typescriptlang.org/tsconfig/#checkJs)
- [TypeScript: JSDoc Reference](https://www.typescriptlang.org/docs/handbook/jsdoc-supported-types.html)
