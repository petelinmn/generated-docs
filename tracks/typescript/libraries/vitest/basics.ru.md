---
title: "vitest: базовая теория"
lang: ru
track: typescript
kind: library
doc: basics
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на vitest 5.1.2, TypeScript 7.0.2 и Node.js 24.15. Время выполнения из вывода убрано.

## Запуск

`vitest run` выполняет все тесты один раз и завершается; без `run` vitest остаётся в режиме наблюдения и перезапускает затронутые тесты при изменении файлов. Два файла с тестами — `calc.test.ts` и `other.test.ts`:

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ other.test.ts > is a second file
 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  2 passed (2)
      Tests  3 passed (3)
```

## Фильтры

Слово после `run` — подстрока пути файла; запускаются только подходящие файлы:

```console
$ npx vitest run calc --reporter=verbose
 RUN  v5.1.2 .

 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

Опция `-t` выбирает тесты по имени (в этом запуске остальные пропускаются):

```console
$ npx vitest run -t adds --reporter=verbose
 RUN  v5.1.2 .

 ↓ other.test.ts > is a second file
 ✓ calc.test.ts > calc > adds
 ↓ calc.test.ts > calc > divides

 Test Files  1 passed | 1 skipped (2)
      Tests  1 passed | 2 skipped (3)
```

Если тестов нет, vitest завершается с кодом 1:

```console
$ npx vitest run
 RUN  v5.1.2 .

No test files found, exiting with code 1

include: **/*.{test,spec}.?(c|m)[jt]s?(x)
exclude:  **/node_modules/**, **/.git/**
```

Для пустого проекта в CI используют `--passWithNoTests`:

```console
$ npx vitest run --passWithNoTests
 RUN  v5.1.2 .

No test files found, exiting with code 0

include: **/*.{test,spec}.?(c|m)[jt]s?(x)
exclude:  **/node_modules/**, **/.git/**
```

## Конфигурация

Файл `vitest.config.ts` описывает, какие файлы считаются тестами (`include`) и что выполнить перед каждым файлом (`setupFiles`). В примере тест вне `tests/` не запускается:

`vitest.config.ts`:

```ts
import { defineConfig } from "vitest/config";

export default defineConfig({
  test: {
    include: ["tests/**/*.test.ts"],
    setupFiles: ["./tests/setup.ts"],
  },
});
```

`tests/setup.ts`:

```ts
import { beforeEach } from "vitest";

beforeEach(() => {
  console.log("setup ran");
});
```

`tests/a.test.ts`:

```ts
import { expect, it } from "vitest";

it("runs", () => {
  expect(true).toBe(true);
});
```

`ignored.test.ts`:

```ts
import { expect, it } from "vitest";

it("is outside include", () => {
  expect(true).toBe(false);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

stdout | tests/a.test.ts > runs
setup ran

 ✓ tests/a.test.ts > runs

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [14 · Тестирование: vitest](../../modules/14-testing-vitest/overview.ru.md)

## Источники

- [Vitest: Getting Started](https://vitest.dev/guide/)
- [Vitest: CLI](https://vitest.dev/guide/cli.html)
- [Vitest: Configuring Vitest](https://vitest.dev/config/)
