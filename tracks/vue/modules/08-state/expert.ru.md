---
title: "08 · Общее состояние: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Общее состояние: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Запись через объект и служебные методы

`api.ts`:

```ts
import { nextTick } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useCart = defineStore('cart', {
  state: () => ({ count: 0, coupon: '' }),
  getters: { double: (state) => state.count * 2 },
  actions: {
    add(by = 1) { this.count += by },
  },
})

setActivePinia(createPinia())
const cart = useCart()
cart.$subscribe((mutation, state) => console.log('changed by', mutation.type, JSON.stringify(state)))
cart.$onAction(({ name, args, after }) => after(() => console.log('action', name, args)))

cart.add(2)
await nextTick()
cart.$patch({ count: 5, coupon: 'NY' })
await nextTick()
cart.$reset()
await nextTick()
console.log(cart.double, cart.$id)
```

```text
action add [ 2 ]
changed by direct {"count":2,"coupon":""}
changed by patch object {"count":5,"coupon":"NY"}
changed by patch function {"count":0,"coupon":""}
0 cart
```

У хранилища есть вторая форма записи: `state`, `getters`, `actions`. Возможности близки; форма с функцией гибче (внутри работают `watch` и composables), форма с объектом привычна после Vuex и сразу имеет `$reset`.

| Средство | Назначение |
|---|---|
| `$patch(obj \| fn)` | несколько изменений одной записью |
| `$subscribe(cb, { detached })` | следить за состоянием |
| `$onAction(cb)` | следить за действиями: `after`, `onError` |
| `$reset()` | начальное состояние (форма с объектом) |
| `$state` | всё состояние, в том числе для замены |
| `$dispose()` | остановить наблюдатели хранилища |
| `storeToRefs(store)` | `ref` для состояния и вычисляемых |
| `skipHydrate(ref)` | не заменять значением с сервера |
| `acceptHMRUpdate` | обновление без потери состояния при разработке |

## Плагин

`plugin.ts`:

```ts
import { createApp, ref } from 'vue'
import { createPinia, defineStore, type PiniaPluginContext } from 'pinia'

function resettable({ store }: PiniaPluginContext) {
  const initial = JSON.stringify(store.$state)
  store.$reset = () => store.$patch(JSON.parse(initial))
}

const pinia = createPinia().use(resettable)
createApp({}).use(pinia)
const useCart = defineStore('cart', () => ({ count: ref(0) }))
const cart = useCart(pinia)
cart.count = 7
cart.$reset()
console.log(cart.count)
```

```text
0
```

Плагин вызывается для каждого хранилища. Так добавляют сброс, сохранение, журнал. У формы с функцией `$reset` по умолчанию бросает ошибку — плагин его заменяет; состояние здесь должно переводиться в JSON.

## Подвохи

`gotcha.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia, storeToRefs } from 'pinia'

const useCart = defineStore('cart', () => {
  const count = ref(0)
  const hidden = ref('forgotten')
  const show = () => hidden.value
  return { count, show }
})

try { useCart() } catch (error) { console.log((error as Error).message.split('\n')[0]) }

setActivePinia(createPinia())
const cart = useCart()
const { count } = cart
const { count: live } = storeToRefs(cart)
const double = computed(() => cart.count * 2)
cart.count = 3
console.log(count, live.value, double.value)
console.log(JSON.stringify(cart.$state))
```

```text
[🍍]: "getActivePinia()" was called but there was no active Pinia. Are you trying to use a store before calling "app.use(pinia)"?
0 3 6
{"count":3}
```

- Без подключённой Pinia вызов хранилища — ошибка.
- Деструктуризация копирует число, `storeToRefs` сохраняет связь.
- `hidden` не возвращено из хранилища, поэтому его нет в `$state`: инструменты разработчика, сохранение и серверный рендеринг его не увидят. Возвращайте всё состояние.

Ещё о `provide`: значение видят только потомки, но не сам компонент; в `app.provide` — все; если передать `count.value`, связь пропадёт — передают сам `ref`.

## Серверный рендеринг

На сервере один процесс обслуживает всех. `export const cart = ref([])` в модуле стал бы общей корзиной посетителей. Pinia создают для каждого запроса заново, её состояние отправляют в браузер и восстанавливают там.

## Вопросы с собеседований

<details>
<summary>Когда нужно хранилище?</summary>


Когда состояние меняют и читают далёкие части приложения. Для остального хватает компонента и `provide`.


</details>

<details>
<summary>Чем Pinia отличается от Vuex?</summary>


Нет мутаций и вложенных модулей, типы выводятся сами, хранилища независимы. Vuex только поддерживается.


</details>

<details>
<summary>Зачем `storeToRefs`?</summary>


Превращает состояние и вычисляемые значения в `ref`, сохраняя связь; действия пропускает.


</details>

<details>
<summary>Чем `provide` отличается от хранилища?</summary>


Действует в ветке дерева, и разным веткам можно дать разные значения; хранилище одно на приложение.


</details>

<details>
<summary>Почему не хранить общий `ref` в модуле?</summary>


В браузере это работает, но на сервере он общий для всех запросов; нет истории и сброса в тестах.


</details>

<details>
<summary>Хранить ли ответы сервера в Pinia?</summary>


Простые — можно, но срок годности, повторы и отмену придётся писать. Для этого есть TanStack Query и Pinia Colada.


</details>

<details>
<summary>Что такое оптимистичное обновление?</summary>


Показ результата до ответа сервера с откатом при сбое.


</details>

<details>
<summary>Можно ли менять состояние хранилища прямо из компонента?</summary>


Можно, но действие даёт имя изменению, одно место для правил и запись в инструментах разработчика.


</details>

<details>
<summary>Как сбросить данные при выходе?</summary>


`$reset` или свои действия всех хранилищ; самый надёжный путь — полная перезагрузка страницы.


</details>

<details>
<summary>Как тестировать хранилище?</summary>


Новый `createPinia()` с `setActivePinia` перед каждым тестом, затем вызов действий и проверка состояния.


</details>

## Чек-лист code review

- В хранилище только общее состояние.
- Вычисляемое — `computed`.
- Нет деструктуризации без `storeToRefs`.
- Всё состояние возвращается наружу.
- Зависимости хранилищ не образуют круг.
- Прочитанное из `localStorage` проверяется, секретов там нет.
- При выходе данные очищаются.

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React: контекст и редьюсеры](../../../react/modules/08-context-and-reducers/overview.ru.md)
- [React: Zustand](../../../react/libraries/zustand/overview.ru.md)

## Источники

- [Pinia: State](https://pinia.vuejs.org/core-concepts/state.html)
- [Pinia: Plugins](https://pinia.vuejs.org/core-concepts/plugins.html)
- [Pinia: Server Side Rendering](https://pinia.vuejs.org/ssr/)
- [Vue: SSR, Cross-Request State Pollution](https://vuejs.org/guide/scaling-up/ssr.html)
