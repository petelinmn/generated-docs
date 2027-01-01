---
title: "14 · SSR и Nuxt: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR и Nuxt: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Поток вместо ожидания

`stream.ts`:

```ts
import { createSSRApp, defineComponent, h, Suspense } from 'vue'
import { pipeToWebWritable } from 'vue/server-renderer'

const Slow = defineComponent({
  async setup() {
    await new Promise((resolve) => setTimeout(resolve, 100))
    return () => h('p', 'reviews')
  },
})
const app = createSSRApp({ render: () => h('main', [h('h1', 'Tea'), h(Suspense, () => h(Slow))]) })
const start = performance.now()
const decoder = new TextDecoder()
pipeToWebWritable(app, {}, new WritableStream<Uint8Array>({
  write: (chunk) => console.log(performance.now() - start < 60 ? 'early:' : 'late: ', decoder.decode(chunk)),
}))
await new Promise((resolve) => setTimeout(resolve, 250))
```

```text
early: <main><h1>Tea</h1>
late:  <p>reviews</p>
late:  </main>
```

Заголовок ушёл сразу, отзывы — когда готовы. Посетитель раньше видит начало, а сервер держит меньше в памяти. Плата: код ответа и заголовки отправлены раньше, чем стало ясно, удалась ли страница; порядок частей — как в документе.

## Отложенная гидратация

`src/main.ts`:

```ts
import { createSSRApp, defineAsyncComponent, h, hydrateOnInteraction, onMounted, ref } from 'vue'
import { renderToString } from 'vue/server-renderer'

const Reviews = {
  setup() {
    const open = ref(false)
    onMounted(() => console.log('reviews are alive'))
    return () => h('button', { onClick: () => { open.value = true } }, open.value ? 'Good tea' : 'Show reviews')
  },
}
const LazyReviews = defineAsyncComponent({
  loader: async () => Reviews,
  hydrate: hydrateOnInteraction('click'),
})
const App = { render: () => h('main', [h(LazyReviews)]) }

const box = document.querySelector('#app')!
box.innerHTML = await renderToString(createSSRApp(App))
createSSRApp(App).mount(box)
console.log('the page is ready')
```

```text
the page is ready
(Show reviews)
> click the button
reviews are alive
(Good tea)
```

Страница готова, а код отзывов не выполнялся, пока на него не нажали; само нажатие не потеряно — Vue повторил его после оживления. Стратегии Vue 3.5: `hydrateOnVisible`, `hydrateOnIdle`, `hydrateOnInteraction`, `hydrateOnMediaQuery`. В Nuxt — компоненты с приставкой: `<LazyReviews hydrate-on-visible />`.

Цель — уменьшить работу при загрузке: содержимое SSR уже видно, а отклик страдает именно от гидратации.

## Как работает гидратация

Компилятор создаёт для сервера другую функцию: она склеивает строки, а не узлы виртуального DOM, поэтому быстрее. В браузере обычная функция `render` строит описание, и Vue обходит существующие элементы, сверяя тип и текст и привязывая обработчики. Невидимые комментарии `<!--[-->` и `<!--]-->` обозначают границы списков; удалите их сжатием HTML — и гидратация сломается.

## Где выполняется код

| Код | Сервер | Браузер |
|---|---|---|
| `setup` | да | да |
| `onServerPrefetch` | да | нет |
| `onMounted`, `onUpdated`, `onUnmounted` | нет | да |
| `watch` с `immediate` | начальный вызов | да |
| `watchEffect` | один начальный запуск | да |
| `watch` без `immediate`, `flush: 'post'` | нет | да |
| `server/` в Nuxt | да | не попадает в сборку |
| `<ClientOnly>` | заменитель | да |

## Nuxt: справочник

| Папка или средство | Назначение |
|---|---|
| `app/pages`, `layouts`, `middleware` | страницы, рамки, охранники |
| `app/composables`, `components` | импортируются сами |
| `server/api`, `server/routes`, `server/middleware` | обработчики Nitro |
| `shared/` | код для обеих сторон |
| `useState` | состояние на запрос, передаётся в браузер |
| `useCookie`, `useRequestHeaders` | cookie и заголовки запроса |
| `useSeoMeta`, `useHead` | заголовок и описание |
| `createError`, `error.vue` | страница ошибки с кодом |
| серверные компоненты `.server.vue` | HTML без JavaScript; экспериментально |

Nitro собирает сервер под Node.js, Deno, Bun и облачные функции. Режим `nuxt generate` создаёт только файлы.

## Подвохи

- **Внутренний запрос без cookie:** `$fetch` на сервере не знает о посетителе. `useFetch` передаёт cookie для своих адресов; иначе — `useRequestFetch`.
- **`useFetch` внутри обработчика** нажатия работает неверно: там нужен `$fetch`.
- **Composable после `await`** в обычной функции теряет контекст Nuxt.
- **Библиотека с `window` при импорте** ломает сервер: файл `.client.vue` или плагин `.client.ts`.
- **Ключи `useAsyncData`** с одинаковым именем делят данные.
- **Часы сервера** — другой часовой пояс, почти всегда UTC.

## Вопросы с собеседований

<details>
<summary>Зачем нужен SSR?</summary>


Раньше показать содержимое и отдать его поисковым системам и соцсетям.


</details>

<details>
<summary>Что такое гидратация?</summary>


Привязка приложения к HTML с сервера: обход элементов и подключение обработчиков без пересоздания.


</details>

<details>
<summary>Отчего возникает расхождение?</summary>


Первая отрисовка в браузере отличается: время, случайность, данные браузера, неверная вложенность.


</details>

<details>
<summary>Чем SSR отличается от SSG?</summary>


HTML создаётся на запрос или при сборке.


</details>

<details>
<summary>Почему нельзя `ref` на уровне модуля?</summary>


Он общий для всех запросов сервера: данные одного посетителя увидит другой.


</details>

<details>
<summary>Чем `useFetch` отличается от `$fetch`?</summary>


Первый запоминает результат сервера и передаёт в браузер; второй — просто запрос.


</details>

<details>
<summary>Почему страница видна, но кнопка не отвечает?</summary>


Гидратация ещё не закончилась. Помогают меньше кода и отложенная гидратация.


</details>

<details>
<summary>Какие хуки не выполняются на сервере?</summary>


`onMounted`, `onUpdated`, `onUnmounted` и связанные с ними.


</details>

<details>
<summary>Как безопасно передать состояние в страницу?</summary>


Экранировать `<` в JSON; лучше — средствами Nuxt или библиотекой `devalue`.


</details>

<details>
<summary>Когда SSR вреден?</summary>


Кабинет за входом, высокая интерактивность, нет ресурсов на сервер: сложность без выигрыша.


</details>

## Чек-лист code review

- Нет состояния на уровне модуля.
- Браузерные функции — в `onMounted`.
- Данные страницы — `useFetch` или `useAsyncData`.
- Личные страницы не кешируются.
- Ошибка отдаёт верный код ответа.
- Секреты — только в закрытой части настроек.
- Предупреждений о гидратации нет.

## Связанные материалы

- [07 · Маршрутизация](../07-routing/overview.ru.md)
- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: серверный рендеринг](../../../react/modules/14-server-rendering/overview.ru.md)

## Источники

- [Vue: SSR API](https://vuejs.org/api/ssr.html)
- [Lazy Hydration](https://vuejs.org/guide/components/async.html#lazy-hydration)
- [Nuxt: Nuxt Lifecycle](https://nuxt.com/docs/4.x/guide/concepts/nuxt-lifecycle)
- [Nitro: Route Rules](https://nitro.build/guide/routing#route-rules)
