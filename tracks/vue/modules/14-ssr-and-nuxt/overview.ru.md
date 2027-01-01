---
title: "14 · SSR и Nuxt"
lang: ru
track: vue
kind: module
doc: overview
slug: 14-ssr-and-nuxt
part: 3
levels: [1, 2, 3, 4]
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR и Nuxt

🌐 **Русский** · [English](overview.en.md)

> Сервер присылает готовую страницу, браузер её оживляет. Один код работает в двух местах.

## Коротко

Модуль о серверном рендеринге (server-side rendering, SSR): зачем он нужен, что такое гидратация, какие правила появляются и что берёт на себя Nuxt.

## Ключевые идеи

- Сервер превращает приложение в HTML, посетитель видит содержимое до загрузки JavaScript.
- Гидратация привязывает обработчики к готовым элементам, не создавая их заново.
- Первая отрисовка в браузере обязана совпасть с серверной.
- Состояние создаётся для каждого запроса отдельно.
- Для настоящего сайта берут Nuxt, а не собирают SSR вручную.

## Минимальный пример

`ssr.ts`:

```ts
import { createSSRApp, ref } from 'vue'
import { renderToString } from 'vue/server-renderer'

const app = createSSRApp({
  setup: () => ({ count: ref(1) }),
  template: '<button @click="count++">In the cart: {{ count }}</button>',
})
console.log(await renderToString(app))
```

```text
<button>In the cart: 1</button>
```

## Когда использовать и когда нет

| Сайт | Способ |
|---|---|
| магазин, новости | SSR |
| документация, блог | готовые файлы при сборке |
| кабинет за входом | обычное приложение в браузере |
| смешанный | Nuxt с правилами для путей |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | готовый HTML с сервера, гидратация, страница на Nuxt |
| [2. Продвинутая теория](advanced.ru.md) | расхождения, состояние на запрос, передача данных, правила путей |
| [3. Экспертная теория](expert.ru.md) | поток, отложенная гидратация, где выполняется код, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 14-ssr-and-nuxt level 5` |
| 6. Тесты | пока не создан — `/learn vue 14-ssr-and-nuxt level 6` |

## Связанные материалы

- [07 · Маршрутизация](../07-routing/overview.ru.md)
- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: серверный рендеринг](../../../react/modules/14-server-rendering/overview.ru.md)
