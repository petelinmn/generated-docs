---
title: "tsx"
lang: ru
track: typescript
kind: library
doc: overview
slug: tsx
part: 2
levels: [1, 2, 3, 4]
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx

🌐 **Русский** · [English](overview.en.md)

> tsx — запуск TypeScript-файлов в Node.js одной командой: стирает типы и понимает ESM, CommonJS и пути из `tsconfig.json`; типы при этом не проверяет.

## Коротко

`tsx` — «Node.js, который понимает TypeScript»: команда `tsx file.ts` запускает файл напрямую, без отдельного шага компиляции. Она работает с ESM и CommonJS, обрабатывает `.ts`, `.mts`, `.cts`, `.tsx`, умеет `paths` из `tsconfig.json` и поддерживает возможности, которые обычный Node.js со стиранием типов не принимает (например, `enum`). Типы `tsx` не проверяет: для проверки нужен `tsc --noEmit`. Используется для скриптов, быстрых экспериментов и запуска тестов; для продакшена код обычно собирают (см. [модуль 16](../../modules/16-build-and-monorepos/overview.ru.md)).

## Ключевые идеи

- `tsx file.ts` запускает файл; аргументы передаются как в Node.js.
- Типы стираются, но не проверяются.
- `.mts`, `.cts`, ESM и CommonJS работают без настройки.
- `paths` из `tsconfig.json` разрешаются.
- `enum` и другие конструкции, требующие генерации кода, работают (в отличие от `node file.ts`).
- `node --import tsx file.ts` подключает тот же загрузчик к обычному `node`.
- Для проверки типов — отдельно `tsc --noEmit`.

## Минимальный пример

`hello.ts`:

```ts
interface User {
  name: string;
}

const u: User = { name: "Ann" };
console.log(`hello, ${u.name}`);
```

```console
$ npx tsx hello.ts
hello, Ann
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Скрипт, прототип, утилита | tsx |
| Запуск ESM+TypeScript без сборки | tsx |
| Продакшен-сервис | собранный JavaScript |
| Нужна проверка типов | `tsc --noEmit` |
| Простые `.ts` без `enum` | `node file.ts` (встроенное стирание типов) |

- ❌ Не считайте запуск через tsx проверкой типов: он запускает и код с ошибками.
- ❌ Не используйте его вместо сборки в продакшене без осознанного решения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск, аргументы, типы не проверяются, ESM и CommonJS |
| [2. Продвинутая теория](advanced.ru.md) | `paths`, `enum`, подключение к `node` через `--import` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript tsx level 5` |
| 6. Тесты | пока не создан — `/learn typescript tsx level 6` |

## Связанные материалы

- [08 · Модули и tsconfig](../../modules/08-modules-and-tsconfig/overview.ru.md)
- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)
- [vitest](../vitest/overview.ru.md)
