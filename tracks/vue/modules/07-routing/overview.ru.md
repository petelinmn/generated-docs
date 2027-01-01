---
title: "07 · Маршрутизация"
lang: ru
track: vue
kind: module
doc: overview
slug: 07-routing
part: 2
levels: [1, 2, 3, 4]
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Маршрутизация

🌐 **Русский** · [English](overview.en.md)

> Маршрутизатор сопоставляет адрес и страницу. Адрес — часть состояния приложения: им делятся, его сохраняют, по нему возвращаются.

## Коротко

Модуль о Vue Router: таблица маршрутов, ссылки, параметры, охранники, загрузка страниц по требованию.

## Ключевые идеи

- `routes` связывает шаблон адреса с компонентом, `RouterView` показывает найденный.
- Переходят через `RouterLink`; из кода — через `router.push`.
- Параметр пути приходит в компонент как props.
- При смене параметра компонент переиспользуется, а не создаётся заново.
- Охранник на клиенте — удобство, а не защита: права проверяет сервер.

## Минимальный пример

`mini.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ path: '/products/:id', name: 'product', component: {} }],
})
await router.push('/products/2?size=m#reviews')
const { name, params, query, hash } = router.currentRoute.value
console.log(name, params, query, hash)
```

```text
product { id: '2' } { size: 'm' } #reviews
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| приложение с несколькими экранами | Vue Router |
| фильтры и номер страницы | строка запроса в адресе |
| вкладки внутри карточки без своего адреса | `ref` и `v-if` |
| сайт с контентом и поисковыми системами | Nuxt |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, ссылки, параметры, страница 404 |
| [2. Продвинутая теория](advanced.ru.md) | вложенные маршруты, охранники, состояние в адресе, ленивая загрузка |
| [3. Экспертная теория](expert.ru.md) | порядок навигации, сопоставление, сбои, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 07-routing level 5` |
| 6. Тесты | пока не создан — `/learn vue 07-routing level 6` |

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React Router](../../../react/libraries/react-router/overview.ru.md)
