---
title: "07 · Маршрутизация: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Маршрутизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Вложенные маршруты

У раздела «Кабинет» общее меню, внутри — свои страницы. Компонент раздела содержит собственный `RouterView`.

`nested.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    {
      path: '/account',
      component: page,
      meta: { auth: true },
      children: [
        { path: '', name: 'profile', component: page },
        { path: 'orders', name: 'orders', component: page },
        { path: 'orders/:id(\\d+)', name: 'order', component: page },
      ],
    },
  ],
})
const route = router.resolve('/account/orders/7')
console.log(route.name, route.params, route.meta)
console.log(route.matched.map((record) => record.path))
console.log(router.resolve({ name: 'order', params: { id: 7 } }).href)
```

```text
order { id: '7' } { auth: true }
[ '/account', '/account/orders/:id(\\d+)' ]
/account/orders/7
```

Найденный маршрут — цепочка записей: родитель и потомок. `meta` родителя достаётся и потомку, поэтому отметку `auth` достаточно поставить один раз. `(\\d+)` ограничивает параметр цифрами.

## Охранник: вход перед заказами

`guard.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const user = { name: '' }
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/', component: page },
    { path: '/login', name: 'login', component: page },
    { path: '/orders', component: page, meta: { auth: true } },
  ],
})

router.beforeEach((to) => {
  if (to.meta.auth && !user.name) return { name: 'login', query: { next: to.fullPath } }
})

await router.push('/orders')
console.log(router.currentRoute.value.fullPath)
user.name = 'Ann'
const { next } = router.currentRoute.value.query
await router.push(typeof next === 'string' && /^\/(?!\/)/.test(next) ? next : '/')
console.log(router.currentRoute.value.fullPath)
```

```text
/login?next=/orders
/orders
```

- Охранник возвращает ничего или `true` — можно, `false` — остаться, адрес — перейти туда.
- После входа человек возвращается, куда шёл. Адрес из `next` проверяется: принимается только путь внутри сайта, иначе ссылкой `?next=https://…` уводят на чужую страницу.
- Код страницы и данные этим не защищены: сервер проверяет права на каждый запрос.

Третий параметр охранника `next()` из старых примеров устарел: его легко вызвать дважды или забыть.

## Состояние в адресе

Поиск, сортировка, вкладка: если человек захочет поделиться видом — место в адресе.

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const names = ['Green tea', 'Black tea', 'Cup']
const route = useRoute()
const router = useRouter()

const search = computed({
  get: () => String(route.query.q ?? ''),
  set: (q) => router.replace({ query: { ...route.query, q: q || undefined } }),
})
const found = computed(() => names.filter((name) => name.toLowerCase().includes(search.value.toLowerCase())))
</script>

<template>
  <input v-model="search" placeholder="Search">
  <p>{{ found.join(', ') }}</p>
  <code>{{ route.fullPath }}</code>
</template>
```

Отдельного `ref` нет: источник истины — адрес, и «Назад» с обновлением страницы работают сами. `replace` не засоряет историю записью на каждую букву; для номера страницы лучше `push`. Пустое значение убирается из адреса через `undefined`.

## Компонент переиспользуется

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import App from './App.vue'
import ProductPage from './ProductPage.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/products/1' },
    { path: '/products/:id', component: ProductPage, props: true },
  ],
})
createApp(App).use(router).mount('#app')
```

```text
mounted 1
Tea
> click two
Cup
```

`src/ProductPage.vue`:

```vue
<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'

const props = defineProps<{ id: string }>()
const title = ref('')

onMounted(() => console.log('mounted', props.id))
watch(
  () => props.id,
  async (id, _old, onCleanup) => {
    const abort = new AbortController()
    onCleanup(() => abort.abort())
    const response = await fetch(`/api/products/${id}`, { signal: abort.signal })
    title.value = (await response.json()).name
  },
  { immediate: true },
)
</script>

<template><h1>{{ title }}</h1></template>
```

`src/App.vue`:

```vue
<template>
  <RouterLink to="/products/1">one</RouterLink> <RouterLink to="/products/2">two</RouterLink>
  <RouterView />
</template>
```

`mounted` сработал один раз: при переходе с товара 1 на товар 2 тот же компонент получил новый `id`. Загрузка только в `onMounted` оставила бы старый товар. Решения: `watch` по параметру, как здесь, или `:key="route.fullPath"` у `RouterView` — тогда страница создаётся заново целиком.

## Ленивая загрузка

```ts
const routes = [
  { path: '/', component: CatalogPage },
  { path: '/admin', component: () => import('./pages/AdminPage.vue') },
]
```

Сборщик вынесет `AdminPage` в отдельный файл и загрузит при первом переходе. Обычно лениво загружают все страницы, кроме первой. Функцию из `defineAsyncComponent` маршруту не передают: у маршрутизатора свой механизм.

## Настройка сервера

При обновлении `/products/2` браузер просит у сервера такой файл, а его нет. Сервер должен отвечать `index.html` на неизвестные пути — например, `try_files $uri $uri/ /index.html` в nginx. Для хостинга без настройки есть `createWebHashHistory()` с адресами вида `/#/products/2`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| данные грузят только в `onMounted` | старые данные после смены параметра | `watch` или `key` |
| фильтры в `ref` | нельзя поделиться, «Назад» сбрасывает | `query` |
| переход по `next` без проверки | перенаправление на чужой сайт | только внутренний путь |
| права проверяются лишь охранником | данные доступны напрямую | проверка на сервере |
| после выкладки не грузится страница | старый файл удалён с сервера | `router.onError`, перезагрузка |

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React Router](../../../react/libraries/react-router/overview.ru.md)

## Источники

- [Navigation Guards](https://router.vuejs.org/guide/advanced/navigation-guards.html)
- [Lazy Loading Routes](https://router.vuejs.org/guide/advanced/lazy-loading.html)
- [Different History modes](https://router.vuejs.org/guide/essentials/history-mode.html)
