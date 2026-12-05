---
title: "vitest: экспертная теория"
lang: ru
track: typescript
kind: library
doc: expert
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Что | Назначение | Замечания |
|---|---|---|
| `vitest` | режим наблюдения | в CI вместо него `vitest run` |
| `vitest run <фильтр>` | один прогон файлов, подходящих под подстроку | проверено выше |
| `-t <имя>` | фильтр по имени теста | остальные пропускаются |
| `--reporter=verbose` | подробный отчёт по тестам | есть и другие репортёры |
| `--passWithNoTests` | не падать, если тестов нет | проверено выше |
| `--project <имя>` | запуск одного проекта | при `projects` |
| `test.include` | шаблоны файлов тестов | проверено выше |
| `test.setupFiles` | код перед каждым файлом | проверено выше |
| `test.projects` | именованные наборы | у каждого свои `test.*` |
| `expect.extend` | свои матчеры | типы — через `declare module "vitest"` |
| `vi.stubEnv`, `vi.unstubAllEnvs` | подмена окружения | сбрасывайте в `afterEach` |
| `it.each` | параметризованные тесты | массив или шаблонная таблица |

> ⚠️ Проверить: остальные опции CLI и конфигурации (`--coverage`, `--shard`, `--changed`, `environment`, `pool`, `browser`) по документации vitest: в этих материалах они не запускались.

## Внутреннее устройство

Vitest использует Vite для преобразования файлов (в том числе стирания типов TypeScript) и запускает тесты в рабочих процессах или потоках; режим наблюдения повторно запускает только затронутые тесты по графу импортов.

> ⚠️ Проверить: детали пула воркеров по умолчанию и построения графа зависимостей в vitest 5 — по документации; не проверялись.

## Подвохи

- **Без `run` vitest не завершается:** в CI это зависание. Проверено: форма вызова — `vitest run`.
- **Тест вне `include` молча не запускается:** в примере с `include` файл `ignored.test.ts` не выполнялся.
- **Тип матчера и его реализация независимы:** `expect.extend` без `declare module` работает в выполнении, но не проходит `tsc`.
- **`setupFiles` выполняются перед каждым файлом тестов,** а не один раз на запуск; для разовой подготовки используют `globalSetup`.

> ⚠️ Проверить: поведение `globalSetup` — по документации; не запускалось.

## Компромиссы и альтернативы

- **vitest или `node:test`:** vitest богаче (моки, снимки, покрытие, типовые тесты) ценой зависимости; `node:test` встроен.
- **`projects` или несколько конфигов:** `projects` объединяет всё в одном запуске и отчёте.
- **Глобалы или явные импорты:** явные импорты прозрачнее и лучше работают с типами.

## Вопросы с собеседований

<details><summary>1. Чем `vitest` отличается от `vitest run`?</summary>

`vitest` остаётся в режиме наблюдения и перезапускает тесты при изменениях; `vitest run` выполняет их один раз и завершается.

→ [основы](basics.ru.md#запуск)

</details>

<details><summary>2. Как запустить один файл или один тест?</summary>

Подстрока пути после `run` выбирает файлы, `-t` — тесты по имени.

→ [основы](basics.ru.md#фильтры)

</details>

<details><summary>3. Что делает `--passWithNoTests`?</summary>

Не считает ошибкой отсутствие тестов.

→ [основы](basics.ru.md#фильтры)

</details>

<details><summary>4. Для чего `include` и `setupFiles`?</summary>

`include` определяет файлы тестов, `setupFiles` — код, выполняемый перед каждым файлом.

→ [основы](basics.ru.md#конфигурация)

</details>

<details><summary>5. Как добавить собственный матчер с типами?</summary>

Зарегистрировать через `expect.extend` и дополнить интерфейс `Matchers` в `declare module "vitest"`.

→ [продвинутая теория](advanced.ru.md#свои-матчеры)

</details>

<details><summary>6. Как подменить переменную окружения в тесте?</summary>

`vi.stubEnv`, а восстановить — `vi.unstubAllEnvs` в `afterEach`.

→ [продвинутая теория](advanced.ru.md#переменные-окружения)

</details>

<details><summary>7. Для чего `projects`?</summary>

Делят запуск на именованные наборы со своей конфигурацией; один запускают через `--project`.

→ [продвинутая теория](advanced.ru.md#проекты)

</details>

<details><summary>8. Проверяет ли vitest типы?</summary>

Нет: типы стираются при преобразовании; проверку выполняет `tsc --noEmit`.

→ [продвинутая теория](advanced.ru.md#частые-ошибки)

</details>

<details><summary>9. Почему в CI используют `vitest run`?</summary>

Режим наблюдения не завершается.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. Что молча не запускается?</summary>

Файл теста вне шаблонов `include`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>11. Когда лучше `node:test`?</summary>

Когда нужна встроенная функциональность без зависимостей и не нужны моки, снимки и покрытие из коробки.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [14 · Тестирование: vitest](../../modules/14-testing-vitest/overview.ru.md)

## Источники

- [Vitest: Guide](https://vitest.dev/guide/)
- [Vitest: API](https://vitest.dev/api/)
- [Vitest: Configuring Vitest](https://vitest.dev/config/)
