---
title: "11 · Тестирование: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компоненты](../04-components/overview.ru.md), [формы](../06-forms/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

После каждой правки приходится заново открывать магазин и нажимать все кнопки. Тест делает это за секунду. После модуля читатель умеет:

- написать и запустить тест компонента;
- повторить в нём действия пользователя;
- понять сообщение упавшего теста.

## Модель: покупатель-робот

Тест — робот, который приходит в магазин с инструкцией: «введи 3, нажми Buy, убедись, что ушло 3». Робот не заглядывает за прилавок: если завтра кладовку переставят, а покупка работает по-прежнему, инструкцию менять не нужно.

```mermaid
flowchart LR
  A["подготовка: mount и props"] --> B["действие: setValue, trigger"]
  B --> C["ожидание: await"]
  C --> D["проверка: text, emitted"]
```

## Что установить

При создании проекта отметьте Vitest или добавьте сами: `npm install -D vitest jsdom @vue/test-utils`.

`vitest.config.ts`:

```ts
import { defineConfig } from 'vitest/config'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  test: { environment: 'jsdom' },
})
```

jsdom — страница без браузера: элементы и события есть, картинки на экране нет.

## Первый компонент

`src/CartButton.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const { stock } = defineProps<{ stock: number }>()
const emit = defineEmits<{ buy: [count: number] }>()
const count = ref(1)
</script>

<template>
  <p v-if="stock === 0">Sold out</p>
  <form v-else @submit.prevent="emit('buy', count)">
    <label>Count <input v-model.number="count" type="number"></label>
    <p v-if="count > stock" role="alert">Only {{ stock }} left</p>
    <button :disabled="count > stock || count < 1">Buy</button>
  </form>
</template>
```

`src/CartButton.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import CartButton from './CartButton.vue'

test('says that the product is sold out', () => {
  const wrapper = mount(CartButton, { props: { stock: 0 } })
  expect(wrapper.text()).toBe('Sold out')
})

test('sends the chosen count', async () => {
  const wrapper = mount(CartButton, { props: { stock: 5 } })
  await wrapper.get('input').setValue(3)
  await wrapper.get('form').trigger('submit')
  expect(wrapper.emitted('buy')).toEqual([[3]])
})

test('does not let buy more than there is', async () => {
  const wrapper = mount(CartButton, { props: { stock: 2 } })
  await wrapper.get('input').setValue(3)
  expect(wrapper.get('[role=alert]').text()).toBe('Only 2 left')
  expect(wrapper.get('button').attributes('disabled')).toBeDefined()
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/CartButton.test.ts > says that the product is sold out
 ✓ src/CartButton.test.ts > sends the chosen count
 ✓ src/CartButton.test.ts > does not let buy more than there is

 Test Files  1 passed (1)
      Tests  3 passed (3)
```

Строки со временем прогона здесь и далее опущены.

- `mount` создаёт компонент с props.
- `get` находит элемент и падает, если его нет; `find` молча вернёт пустой результат.
- `setValue` вводит значение, `trigger` вызывает событие.
- `emitted('buy')` — список всех отправок события, каждая со списком данных: отсюда `[[3]]`.
- Название теста говорит, что умеет компонент. Упавший тест тогда сам объясняет поломку.

Элемент с `role="alert"` найден по роли, а не по классу: класс сменят при правке оформления, а роль нужна и людям с программой чтения.

## Зачем `await`

`src/CartButton.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import { defineComponent, h, ref } from 'vue'

const Counter = defineComponent(() => {
  const count = ref(0)
  return () => h('button', { onClick: () => count.value++ }, String(count.value))
})

test('counts clicks', () => {
  const wrapper = mount(Counter)
  wrapper.get('button').trigger('click')
  expect(wrapper.text()).toBe('1')
})
```

```bash
npx vitest run
```

```text
 RUN  v5.1.2

 ❯ src/CartButton.test.ts (1 test | 1 failed)
   × counts clicks

⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  src/CartButton.test.ts > counts clicks
AssertionError: expected '0' to be '1' // Object.is equality

Expected: "1"
Received: "0"

 ❯ src/CartButton.test.ts:13:26
     11|   const wrapper = mount(Counter)
     12|   wrapper.get('button').trigger('click')
     13|   expect(wrapper.text()).toBe('1')
       |                          ^
     14| })
     15|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯

 Test Files  1 failed (1)
      Tests  1 failed (1)
```

Тест ожидал «1», а на странице «0». Счётчик уже увеличен, но Vue обновляет DOM в следующем такте (см. [реактивность](../02-reactivity/advanced.ru.md)). `await wrapper.get('button').trigger('click')` дожидается обновления.

## Когда использовать

**Подходит:** расчёт цены, проверка формы, условия показа, исправленная ошибка — чтобы не вернулась.

**Не подходит, лучше взять другое:**

- точное положение на экране → браузерный тест;
- тип props → `vue-tsc`;
- вёрстка без логики → посмотреть глазами.

| | Тест функции | Тест компонента | Сквозной тест |
|---|---|---|---|
| Скорость | миллисекунды | десятки миллисекунд | секунды |
| Что заменено | ничего | браузер, сервер | ничего |
| Уверенность | одно правило | один экран | весь путь |
| Сколько | много | достаточно | несколько |

## Попробуйте сами

<details>
<summary>Уберите из компонента `|| count < 1`. Упадёт ли какой-нибудь тест?</summary>


Нет: покупка нуля товаров не проверяется. Добавьте тест — это и есть найденный пробел.


</details>

<details>
<summary>Замените `form` `trigger('submit')` на нажатие кнопки. Сработает?</summary>


В jsdom — только если компонент добавлен в документ: `mount(C, { attachTo: document.body })`. Поэтому проще отправить форму.


</details>

<details>
<summary>Переименуйте внутренний `count` в `amount`. Нужно ли менять тесты?</summary>


Нет: они знают только то, что видит пользователь.


</details>

## Ошибки новичка

- ❌ Нет `await` у `trigger` → ✅ ждать обновления.
- ❌ Проверять `wrapper.vm.count` → ✅ проверять текст.
- ❌ Искать по классу оформления → ✅ по роли, подписи, тексту.
- ❌ Тест без `expect` → ✅ хотя бы одна проверка.

## Итоги

- Подготовить, сделать, подождать, проверить.
- Проверяется видимое: текст и события.
- Чем проще часть, тем дешевле тест.

**Дальше:** почему DOM обновляется не сразу и как Vue узнаёт об изменениях — в [модуле 12](../12-reactivity-internals/overview.ru.md).

## Связанные материалы

- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: тестирование](../../../react/modules/10-testing/overview.ru.md)
- [JavaScript: тестирование](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Vue: Testing](https://vuejs.org/guide/scaling-up/testing.html)
- [Vue Test Utils: A Crash Course](https://test-utils.vuejs.org/guide/essentials/a-crash-course.html)
- [Vitest: Getting Started](https://vitest.dev/guide/)
