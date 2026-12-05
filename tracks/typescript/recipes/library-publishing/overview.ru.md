---
title: "Публикация библиотеки"
lang: ru
track: typescript
kind: recipe
doc: overview
slug: library-publishing
part: 3
levels: [1, 2, 3, 4]
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Публикация библиотеки

🌐 **Русский** · [English](overview.en.md)

> Рецепт: опубликовать библиотеку на TypeScript так, чтобы её можно было импортировать и из ESM, и из CommonJS, с типами и без лишних файлов в пакете.

## Коротко

Потребитель получает не ваши исходники, а собранный пакет: JavaScript, файлы деклараций `.d.ts` и `package.json`. Рецепт собирает пакет `tsc` (JavaScript и `.d.ts`), описывает точки входа полем `exports` с условием `types`, ограничивает состав пакета полем `files` и проверяет результат: импорт по имени пакета, проверка типов со стороны потребителя и список файлов `npm pack --dry-run`. Для двойной поставки (ESM и CommonJS) добавляется вторая сборка и условия `import` и `require`. Рецепт опирается на [модуль 08](../../modules/08-modules-and-tsconfig/overview.ru.md), [модуль 15](../../modules/15-declaration-files/overview.ru.md) и [модуль 16](../../modules/16-build-and-monorepos/overview.ru.md).

## Ключевые идеи

- `exports` — единственный публичный интерфейс пакета; всё остальное закрыто.
- Условие `types` указывают первым, а `default` — последним.
- `files` ограничивает содержимое пакета (`npm pack --dry-run` показывает его).
- Проверяйте пакет глазами потребителя, а не из исходников.
- Двойная поставка требует отдельных деклараций для CommonJS (`.d.cts`).
- Версия и изменения подчиняются семантическому версионированию.
- Публикация необратима: сначала — пробный запуск.

## Минимальный пример

```json
// package.json
{
  "name": "mylib",
  "version": "1.0.0",
  "type": "module",
  "exports": {
    ".": {
      "types": "./dist/index.d.ts",
      "default": "./dist/index.js"
    }
  },
  "files": [
    "dist"
  ]
}
```

```console
$ npx tsc -p .
$ ls dist
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
$ node check.mjs   # imports the package by its own name
3
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Библиотека для внешних потребителей | собранный пакет с `exports` и `.d.ts` |
| Только ESM-потребители | ESM без CommonJS |
| Внутренний пакет монорепозитория | можно отдавать исходники ([рецепт](../monorepo-setup/overview.ru.md)) |
| Нужен CommonJS | двойная поставка |

- ❌ Не публикуйте исходные `.ts` вместо собранного кода без причины.
- ❌ Не оставляйте `exports` пустым: внутренности станут публичными.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `package.json`, `exports`, `files`, `npm pack --dry-run` |
| [2. Продвинутая теория](advanced.ru.md) | закрытые внутренности, проверка потребителем, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript library-publishing level 5` |
| 6. Тесты | пока не создан — `/learn typescript library-publishing level 6` |

## Связанные материалы

- [08 · Модули и tsconfig](../../modules/08-modules-and-tsconfig/overview.ru.md)
- [15 · Файлы деклараций](../../modules/15-declaration-files/overview.ru.md)
- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)
- [Монорепозиторий](../monorepo-setup/overview.ru.md)
