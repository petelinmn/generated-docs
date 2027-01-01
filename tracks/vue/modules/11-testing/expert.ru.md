---
title: "11 · Тестирование: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Заглушки и `Teleport`

`src/SlowChart.vue`:

```vue
<script setup lang="ts">
defineProps<{ points: number[] }>()
console.log('drawing a chart')
</script>

<template><canvas /></template>
```

`src/SalesReport.vue`:

```vue
<script setup lang="ts">
import SlowChart from './SlowChart.vue'

const points = [3, 5, 8]
</script>

<template><h1>Sales</h1><SlowChart :points /><Teleport to="body"><p class="toast">Updated</p></Teleport></template>
```

`src/SalesReport.test.ts`:

```ts
import { enableAutoUnmount, mount } from '@vue/test-utils'
import { afterEach, expect, test } from 'vitest'
import SalesReport from './SalesReport.vue'
import SlowChart from './SlowChart.vue'

enableAutoUnmount(afterEach)

test('passes the points to the chart', () => {
  const wrapper = mount(SalesReport, { global: { stubs: { SlowChart: true } } })
  expect(wrapper.getComponent(SlowChart).props('points')).toEqual([3, 5, 8])
  expect(wrapper.html()).toContain('<slow-chart-stub')
})

test('the teleported text is not inside the wrapper', () => {
  const wrapper = mount(SalesReport, { global: { stubs: { SlowChart: true } } })
  expect(wrapper.find('.toast').exists()).toBe(false)
  expect(document.querySelectorAll('.toast')).toHaveLength(1)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/SalesReport.test.ts > passes the points to the chart
 ✓ src/SalesReport.test.ts > the teleported text is not inside the wrapper

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

- Тяжёлый график заменён заглушкой: его код не выполнялся, но полученные props проверить можно.
- Содержимое `Teleport` лежит вне обёртки, ищите его в `document` или замените `Teleport` заглушкой.
- `enableAutoUnmount` убирает компоненты после каждого теста: иначе второй тест нашёл бы два сообщения.

`shallowMount` заменяет всех потомков сразу. Он быстр, но проверяет компонент, которого в приложении не существует; применяйте редко.

## Инструменты

| Инструмент | Сильная сторона | Ограничение |
|---|---|---|
| Vitest и jsdom | скорость, простота | нет размеров, прокрутки, CSS-раскладки |
| Vitest Browser Mode | компонент в настоящем браузере | медленнее, нужен браузер |
| Testing Library (`@testing-library/vue`) | поиск по ролям, стиль «как пользователь» | меньше доступа к событиям компонента |
| Playwright | весь путь, разные браузеры | секунды на тест |
| Storybook | каталог состояний, снимки экрана | поддержка историй |

## Справочник Vue Test Utils

| Возможность | Назначение |
|---|---|
| `get`, `find`, `findAll`, `getComponent` | поиск |
| `text()`, `html()`, `attributes()`, `props()`, `classes()` | чтение |
| `setValue`, `trigger`, `setProps` | действия, все с `await` |
| `emitted()` | события компонента |
| `slots`, `attrs` в `mount` | содержимое слотов, атрибуты |
| `global.plugins`, `provide`, `stubs`, `mocks` | окружение |
| `attachTo` | добавить в документ: фокус, отправка формы |
| `config.global` | общие настройки всех тестов |

## Откуда берётся нестабильность

- настоящее время и случайность → поддельные часы, фиксированные значения;
- порядок тестов → общего состояния быть не должно; проверяется `--sequence.shuffle`;
- ожидание «на глазок» → `vi.waitFor` или ожидание условия;
- настоящая сеть → ответы в тесте;
- часовой пояс и язык сервера сборки → задавать явно.

## Подвохи

- **Тест зелёный и без кода:** сначала увидьте, что он падает.
- **`find` не падает**, а `exists()` забыли: берите `get`.
- **`toBe` для объектов** сравнивает ссылку; нужен `toEqual`.
- **Предупреждения Vue** не роняют тест: можно превратить их в ошибки через `config.global.config.warnHandler`.
- **Покрытие 100 %** означает «строка выполнена», а не «поведение проверено».
- **Типы в тестах Vitest не проверяет:** запускайте `vue-tsc` и для них.

## Вопросы с собеседований

<details>
<summary>Что проверять в компоненте?</summary>


Вход и выход: props, слоты, действия — и текст, события, доступность. Не внутренние переменные.


</details>

<details>
<summary>Зачем `await` после `trigger`?</summary>


Vue обновляет DOM асинхронно, в очереди.


</details>

<details>
<summary>Чем `mount` отличается от `shallowMount`?</summary>


Второй заменяет потомков заглушками; первый проверяет настоящие связи.


</details>

<details>
<summary>Чем `nextTick` отличается от `flushPromises`?</summary>


Первый ждёт обновления DOM, второй — всех уже готовых промисов, например ответа подменённого `fetch`.


</details>

<details>
<summary>Как проверить composable?</summary>


В `effectScope`, а если есть хуки жизненного цикла — в маленьком компоненте.


</details>

<details>
<summary>Что подменять?</summary>


Границы: сеть, время, случайность, браузерные функции. Свой код — по возможности настоящий.


</details>

<details>
<summary>Почему не писать только сквозные тесты?</summary>


Медленные, сложнее искать причину, труднее создать редкие случаи.


</details>

<details>
<summary>Полезны ли снимки HTML?</summary>


Для маленьких устойчивых фрагментов. Большие меняются от каждой правки и обновляются не глядя.


</details>

<details>
<summary>Как искать элементы?</summary>


По роли, подписи, тексту; `data-testid` — когда иного нет; классы оформления — никогда.


</details>

<details>
<summary>Что делать с нестабильным тестом?</summary>


Найти источник (время, порядок, сеть). Повторный запуск только прячет ошибку.


</details>

## Чек-лист code review

- Название теста описывает поведение.
- Тест падает, если сломать код.
- Нет `vm` и внутренних переменных.
- Нет `setTimeout` и настоящей сети.
- Проверены ошибка и пустой случай.
- Подмены сняты, компоненты убраны.
- Исправленная ошибка закреплена тестом.

## Связанные материалы

- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: тестирование](../../../react/modules/10-testing/overview.ru.md)
- [JavaScript: тестирование](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Vue Test Utils: API](https://test-utils.vuejs.org/api/)
- [Vitest: Browser Mode](https://vitest.dev/guide/browser/)
- [Testing Library: queries](https://testing-library.com/docs/queries/about)
- [Playwright: Best Practices](https://playwright.dev/docs/best-practices)
