---
title: "Тестирование: vitest: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Тестирование: vitest: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `describe`, `it`, `test` | структура тестов | `it` и `test` — синонимы |
| `it.each(table)` | параметризация | `%i`, `%s` подставляют значения |
| `it.skip`, `it.todo`, `it.fails` | управление запуском | `fails` ждёт падения |
| `it.concurrent` | параллельный запуск внутри файла | порядок завершения не определён |
| `beforeEach`, `afterEach`, `beforeAll`, `afterAll` | хуки | выполняются вокруг тестов |
| `expect(x).toBe(y)` | идентичность (`Object.is`) | для объектов — `toEqual` |
| `toEqual`, `toStrictEqual` | структурное сравнение | `toStrictEqual` учитывает `undefined`-свойства |
| `toThrow` | исключение | функция-обёртка: `expect(() => f())` |
| `resolves`, `rejects` | промисы | нужен `await` |
| `vi.fn`, `vi.spyOn`, `vi.mocked` | моки и шпионы | `mockRestore` возвращает оригинал |
| `vi.mock(path, factory)` | подмена модуля | поднимается наверх файла |
| `vi.useFakeTimers`, `vi.advanceTimersByTime` | таймеры | не забудьте `useRealTimers` |
| `test.extend` | фикстуры | значения создаются на каждый тест |
| `toMatchInlineSnapshot` | снимок | записывается в файл |
| `expectTypeOf` | тесты типов | файлы `*.test-d.ts`, `--typecheck` |
| `--coverage.provider=v8` | покрытие | пакет `@vitest/coverage-v8` |
| `-t <шаблон>` | фильтр по имени | |
| `vitest run`, `vitest` | один прогон, наблюдение | `run` завершается кодом 1 при падении |

Опции конфигурации (`pool`, `projects`, `setupFiles`, `alias` и др.) в таблицу не включены: их список меняется между версиями — смотрите [Configuring](https://vitest.dev/config/).

## Внутреннее устройство

vitest использует Vite для преобразования TypeScript в JavaScript «на лету» (типы только стираются, проверка не выполняется) и запускает тестовые файлы в изолированных рабочих процессах или потоках, поэтому состояние модулей одного файла не просачивается в другой. `vi.mock` поднимается наверх файла на этапе преобразования — потому подмена действует до того, как загрузятся импорты. Тесты типов (`*.test-d.ts`) не выполняются: vitest вызывает компилятор и сообщает его ошибки как падение теста.

> ⚠️ Проверить: какой пул (потоки или процессы) используется по умолчанию в vitest 5.1.2, и как именно vitest вызывает компилятор в режиме `--typecheck` (используется ли `tsc` из TypeScript 7).

## Подвохи

- **vitest не проверяет типы.** Тест с типовой ошибкой запустится и пройдёт: типы проверяют отдельно (`tsc --noEmit`) или режимом `--typecheck`.
- **`toEqual` скрывает лишние `undefined`-свойства** (см. продвинутую теорию); для точного сравнения берите `toStrictEqual`.
- **`toThrow` требует функции**, а не вызова: `expect(div(1, 0)).toThrow()` бросит исключение до проверки.
- **Фальшивые таймеры остаются включёнными**, пока не вызван `vi.useRealTimers()`.
- **`it.concurrent` и общее состояние** дают нестабильные тесты.
- **`globals: true` без типов** работает во время выполнения, но `tsc` сообщает об ошибке.
- **Проверки `resolves`/`rejects` без `await`** не дожидаются результата, и тест проходит раньше времени.

## Компромиссы и альтернативы

- **vitest или `node:test`:** vitest богаче (моки, снимки, типы, покрытие) и быстро запускает TypeScript; `node:test` не требует зависимостей.
- **Моки или настоящие зависимости:** моки быстрее, но могут расходиться с реальным поведением; для границ (сеть, время) моки уместны.
- **Снимки или явные проверки:** снимки удобны для больших структур, но принимают любые изменения при слепом обновлении.
- **Тесты типов:** `expectTypeOf` проверяет типы в сочетании с запуском; для библиотек типов полезен и помощник `Equal<A, B>` (см. [модуль 11](../11-mapped-and-template-literal-types/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Чем `vitest run` отличается от `vitest`?</summary>

`vitest run` выполняет тесты один раз и завершается (код 1 при падении); `vitest` держит режим наблюдения и перезапускает затронутые тесты.

→ [основы](basics.ru.md#первый-тест)

</details>

<details><summary>2. Чем `toBe` отличается от `toEqual`?</summary>

`toBe` сравнивает по `Object.is` (идентичность), `toEqual` — структурно.

→ [экспертная теория](expert.ru.md#справочник)

</details>

<details><summary>3. Чем `toEqual` отличается от `toStrictEqual`?</summary>

`toEqual` игнорирует свойства со значением `undefined`, `toStrictEqual` их учитывает.

→ [продвинутая теория](advanced.ru.md#сравнение-toequal-и-tostrictequal)

</details>

<details><summary>4. Почему `expect(div(1, 0)).toThrow()` не работает?</summary>

Вызов выполняется до `expect` и бросает исключение; нужна функция-обёртка: `expect(() => div(1, 0)).toThrow()`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>5. Как проверить асинхронный код?</summary>

`async`-тест и `await expect(promise).resolves.toBe(...)` или `.rejects.toThrow(...)`.

→ [основы](basics.ru.md#асинхронные-тесты)

</details>

<details><summary>6. Что делает `vi.fn()`?</summary>

Создаёт функцию-заглушку, запоминающую вызовы и аргументы; возвращаемое значение настраивается `mockReturnValue` и подобными.

→ [продвинутая теория](advanced.ru.md#моки-шпионы-и-таймеры)

</details>

<details><summary>7. Почему `vi.mock` действует на импорты выше него?</summary>

Вызов поднимается (hoisting) наверх файла на этапе преобразования.

→ [продвинутая теория](advanced.ru.md#подмена-модуля)

</details>

<details><summary>8. Как проверить код, зависящий от времени?</summary>

`vi.useFakeTimers()` и `vi.advanceTimersByTime(ms)`; затем `vi.useRealTimers()`.

→ [продвинутая теория](advanced.ru.md#моки-шпионы-и-таймеры)

</details>

<details><summary>9. Проверяет ли vitest типы?</summary>

Нет: типы только стираются. Проверка — отдельно `tsc --noEmit` или `--typecheck` с `expectTypeOf`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. Что нужно для измерения покрытия?</summary>

Отдельный пакет, например `@vitest/coverage-v8`, и флаг `--coverage`.

→ [продвинутая теория](advanced.ru.md#покрытие)

</details>

<details><summary>11. Зачем `types: ["vitest/globals"]`?</summary>

При `globals: true` имена `test` и `expect` доступны во время выполнения, а компилятору нужны их объявления.

→ [продвинутая теория](advanced.ru.md#конфигурация-и-глобалы)

</details>

<details><summary>12. Что делает `it.fails`?</summary>

Ожидает, что тест упадёт: пока он падает, считается успешным (отметка «ожидаемое падение»).

→ [продвинутая теория](advanced.ru.md#пропуск-todo-и-ожидаемое-падение)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [vitest](../../libraries/vitest/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [Vitest: API Reference](https://vitest.dev/api/)
- [Vitest: Mocking](https://vitest.dev/guide/mocking.html)
- [Vitest: Testing Types](https://vitest.dev/guide/testing-types.html)
- [Vitest: Configuring](https://vitest.dev/config/)
