---
title: "07 · Маршрутизация: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Маршрутизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Порядок навигации

`order.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/', component: page },
    { path: '/a', component: page, beforeEnter: () => console.log('beforeEnter of the route') },
  ],
})
await router.push('/')
router.beforeEach(() => console.log('beforeEach'))
router.beforeResolve(() => console.log('beforeResolve'))
router.afterEach((to) => console.log('afterEach', to.path))
await router.push('/a')
await router.push('/a?tab=2')
```

```text
beforeEach
beforeEnter of the route
beforeResolve
afterEach /a
beforeEach
beforeResolve
afterEach /a
```

При втором переходе сменилась только строка запроса: маршрут тот же, поэтому `beforeEnter` не вызван. Полный порядок:

1. `onBeforeRouteLeave` уходящих компонентов;
2. `beforeEach`;
3. `beforeRouteUpdate` / `onBeforeRouteUpdate` переиспользуемых;
4. `beforeEnter` маршрута;
5. загрузка ленивых компонентов;
6. `beforeRouteEnter` новых;
7. `beforeResolve` — всё готово, последний шанс остановить;
8. навигация подтверждена, `afterEach`, обновление DOM.

`afterEach` подходит для заголовка страницы и аналитики: отменить переход он не может.

## Сопоставление

`match.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/:rest(.*)*', name: 'not-found', component: page },
    { path: '/products/:id', name: 'product', component: page },
    { path: '/products/new', name: 'new', component: page },
    { path: '/orders/:id(\\d+)', name: 'order', component: page },
    { path: '/docs/:path+', name: 'docs', component: page },
    { path: '/news/:page?', name: 'news', component: page },
  ],
})
for (const path of ['/products/new', '/products/7', '/orders/7', '/orders/x', '/docs/a/b', '/news', '/Products/7/']) {
  const { name, params } = router.resolve(path)
  console.log(path.padEnd(14), name, JSON.stringify(params))
}
```

```text
/products/new  new {}
/products/7    product {"id":"7"}
/orders/7      order {"id":"7"}
/orders/x      not-found {"rest":["orders","x"]}
/docs/a/b      docs {"path":["a","b"]}
/news          news {}
/Products/7/   product {"id":"7"}
```

- Порядок в таблице не важен: у каждого шаблона есть оценка точности, и `new` побеждает `:id`, хотя записан позже.
- `+` — один и больше сегментов, `*` — ноль и больше, `?` — ноль или один. Повторяемые параметры приходят массивом.
- Регистр и завершающая косая черта по умолчанию не важны; это меняют `sensitive` и `strict`.

## Сбои навигации

`failure.ts`:

```ts
import { createMemoryHistory, createRouter, isNavigationFailure, NavigationFailureType } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ path: '/', component: page }, { path: '/edit', component: page }, { path: '/list', component: page }],
})
await router.push('/edit')
const stop = router.beforeEach((_to, from) => from.path !== '/edit')

const blocked = await router.push('/list')
console.log(isNavigationFailure(blocked, NavigationFailureType.aborted), router.currentRoute.value.path)
stop()
const same = await router.push('/edit')
console.log(isNavigationFailure(same, NavigationFailureType.duplicated))
console.log(await router.push('/list'))
```

```text
true /edit
true
undefined
```

`push` не бросает исключение, когда переход отменён: он возвращает описание сбоя, а при успехе — `undefined`. Это нужно проверять, если после перехода закрывают окно или показывают сообщение.

## Справочник

| Возможность | Назначение |
|---|---|
| `scrollBehavior(to, from, saved)` | прокрутка после перехода; `saved` — для «Назад» |
| `redirect`, `alias` | перенаправление; второй адрес той же страницы |
| `components` и `RouterView name` | несколько мест на странице |
| `router.addRoute`, `removeRoute` | маршруты во время работы |
| `RouteMeta` (расширение типа) | типы для `meta` |
| `router.isReady()` | первая навигация завершена; нужно для SSR и тестов |
| `RouterLink` `active-class`, `aria-current` | отметка текущей ссылки |
| маршруты из файлов (`vue-router/vite`) | таблица по папке `src/pages` с типами |

## Подвохи

- **Перехват `/:rest(.*)*` без `*` в конце** кодирует косые черты при переходе по имени.
- **`params` без места в пути отбрасываются:** передать так объект на страницу нельзя; используйте `state`, `query` или хранилище.
- **Деструктуризация `const { query } = useRoute()`** теряет обновления: `route` — реактивный объект.
- **`useRoute()` после `await`** или вне `setup` не работает.
- **Бесконечное перенаправление:** охранник отправляет на вход и со страницы входа.
- **Фокус не переходит:** после смены экрана программа чтения молчит; переводите фокус на заголовок.

## Вопросы с собеседований

<details>
<summary>Чем `RouterLink` лучше `<a>`?</summary>


Не перезагружает страницу, отмечает текущую ссылку, строит адрес по имени; при этом остаётся настоящей ссылкой.


</details>

<details>
<summary>Чем история HTML5 отличается от хеша?</summary>


Обычные адреса требуют настройки сервера; хеш серверу не передаётся, зато адреса хуже и для SSR он не подходит.


</details>

<details>
<summary>Почему данные не обновились при переходе с товара на товар?</summary>


Компонент переиспользован, `onMounted` не вызван. Нужен `watch` или `key`.


</details>

<details>
<summary>Чем `params` отличаются от `query`?</summary>


`params` — часть шаблона пути и определяют ресурс; `query` необязательны и описывают вид.


</details>

<details>
<summary>Как защитить страницу администратора?</summary>


Охранник убирает её из интерфейса, но данные защищает только сервер.


</details>

<details>
<summary>Что вернёт `router.push`, если охранник запретил переход?</summary>


Промис с объектом сбоя `NavigationFailure`, а не исключение.


</details>

<details>
<summary>Когда `beforeEnter` не вызывается?</summary>


При смене параметров, запроса или хеша в пределах того же маршрута.


</details>

<details>
<summary>Зачем ленивые маршруты?</summary>


Первая загрузка содержит только код нужной страницы.


</details>

<details>
<summary>Где загружать данные: до перехода или после?</summary>


После — экран меняется сразу и показывает загрузку; до (в охраннике) — переход ждёт данных. Первое обычно приятнее.


</details>

<details>
<summary>Как восстановить прокрутку по кнопке «Назад»?</summary>


`scrollBehavior` возвращает `saved`, если оно есть, иначе начало страницы.


</details>

## Чек-лист code review

- Внутренние ссылки — `RouterLink`, по имени.
- Смена параметра обновляет данные и отменяет прежний запрос.
- Фильтры и страница — в `query`.
- Есть «не найдено» для адреса и для объекта.
- Адрес возврата проверен.
- Страницы загружаются лениво, сбой загрузки обработан.
- Права проверяет сервер.

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React Router](../../../react/libraries/react-router/overview.ru.md)

## Источники

- [Navigation Guards: The Full Navigation Resolution Flow](https://router.vuejs.org/guide/advanced/navigation-guards.html)
- [Routes' Matching Syntax](https://router.vuejs.org/guide/essentials/route-matching-syntax.html)
- [Waiting for the result of a Navigation](https://router.vuejs.org/guide/advanced/navigation-failures.html)
- [Scroll Behavior](https://router.vuejs.org/guide/advanced/scroll-behavior.html)
