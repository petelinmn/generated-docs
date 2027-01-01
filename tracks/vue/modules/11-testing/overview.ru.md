---
title: "11 · Тестирование"
lang: ru
track: vue
kind: module
doc: overview
slug: 11-testing
part: 2
levels: [1, 2, 3, 4]
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тест действует как пользователь: нажимает и читает. Внутренности компонента он не трогает.

## Коротко

Модуль о тестах приложения на Vue: функции, хранилища, компоненты и путь пользователя в браузере.

## Ключевые идеи

- Правила — в обычных функциях, их проверяют быстрее всего.
- Компонент: даём props, нажимаем, смотрим на текст и события.
- DOM обновляется не сразу: после действия нужен `await`.
- Подменяют только границы: сеть и время.
- Несколько главных путей проверяют в настоящем браузере.

## Минимальный пример

`src/sum.test.ts`:

```ts
import { expect, test } from 'vitest'

const total = (prices: number[]) => prices.reduce((sum, price) => sum + price, 0)

test('sums the prices', () => {
  expect(total([5, 12])).toBe(17)
})
```

```bash
npx vitest run
```

```text
 RUN  v5.1.2

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Когда использовать и когда нет

| Что проверить | Средство |
|---|---|
| расчёт, composable, хранилище | Vitest |
| поведение компонента | Vue Test Utils или Testing Library |
| путь покупки целиком | Playwright |
| внешний вид | снимки экрана в браузере |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | первый тест компонента, действия пользователя, события |
| [2. Продвинутая теория](advanced.ru.md) | сервер, хранилище, маршрутизатор, composables, время |
| [3. Экспертная теория](expert.ru.md) | что тестировать, браузерные тесты, нестабильность, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 11-testing level 5` |
| 6. Тесты | пока не создан — `/learn vue 11-testing level 6` |

## Связанные материалы

- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: тестирование](../../../react/modules/10-testing/overview.ru.md)
- [JavaScript: тестирование](../../../javascript/modules/15-testing/overview.ru.md)
