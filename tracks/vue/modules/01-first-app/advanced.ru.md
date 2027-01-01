---
title: "01 · Первое приложение: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · Первое приложение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Что в проекте

```text
shop/
├── index.html            the entry page
├── vite.config.ts        the settings of the build
├── tsconfig.json         links to tsconfig.app.json and tsconfig.node.json
├── env.d.ts              types of Vite: import.meta.env, pictures
├── public/               files copied as is
└── src/
    ├── main.ts           createApp(App).mount('#app')
    ├── App.vue
    ├── assets/           pictures and styles processed by the build
    └── components/
```

| Команда | Что делает |
|---|---|
| `npm run dev` | сервер разработки с мгновенным обновлением (HMR) |
| `npm run type-check` | проверка типов, в том числе в шаблонах (`vue-tsc`) |
| `npm run build` | проверка типов и готовая сборка в `dist/` |
| `npm run preview` | посмотреть готовую сборку локально |

Vite сам типы не проверяет: он только убирает их. Ошибки типов показывают редактор и `vue-tsc`. Расширение для VS Code — Vue (Official), для браузера — Vue DevTools.

## Настройка приложения

`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'

const app = createApp(App)

app.config.errorHandler = (error, _instance, info) => {
  console.log('reported:', (error as Error).message, '|', info)
}
app.config.globalProperties.$currency = 'RUB'
app.mount('#app')

declare module 'vue' {
  interface ComponentCustomProperties {
    $currency: string
  }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
function pay() {
  throw new Error('no money')
}
</script>

<template>
  <p>250 {{ $currency }}</p>
  <button @click="pay">Pay</button>
</template>
```

```text
250 RUB
(Pay)
> click Pay
reported: no money | native event handler
```

`createApp` возвращает объект приложения. До `mount` к нему подключают библиотеки (`app.use(router)`), общие компоненты (`app.component`), директивы и обработчик ошибок. `errorHandler` получает ошибки из обработчиков событий, рендеринга, хуков и наблюдателей — здесь удобно отправлять их в систему мониторинга. Второй параметр — экземпляр компонента, третий в разработке — место ошибки.

На одной странице может работать несколько приложений: у каждого свои настройки.

## Переменные окружения

```bash
# .env                 loaded always
VITE_API_URL=https://api.example.com
# .env.development     only for npm run dev
VITE_API_URL=http://localhost:3000
```

В коде значение доступно как `import.meta.env.VITE_API_URL`. Вместо переменной при сборке подставляется её текст, поэтому секретам там не место: их увидит любой посетитель. Переменные без префикса `VITE_` в код не попадают.

Файлы из `src/assets` импортируют или указывают относительным путём: сборка добавит к имени хеш. Файлы из `public` доступны от корня: `/tea.png`.

## Vue без сборки

```html
<div id="app">
  <button @click="count++">Clicked: {{ count }}</button>
</div>

<script type="module">
  import { createApp, ref } from 'https://unpkg.com/vue@3/dist/vue.esm-browser.js'

  createApp({
    setup() {
      const count = ref(0)
      return { count }
    },
  }).mount('#app')
</script>
```

Шаблон компилируется прямо в браузере. Так оживляют готовую страницу. Минусы: больше размер, нет однофайловых компонентов, проверки типов и `<script setup>`; нужен Content Security Policy с `unsafe-eval`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| секрет в `VITE_…` | утечка | хранить на сервере |
| путь `src="./tea.png"` строкой в данных | файл не попадёт в сборку | `import tea from './assets/tea.png'` |
| выключенный `type-check` в CI | ошибки шаблонов доходят до пользователя | `npm run build` со всеми шагами |
| настройка после `mount` | не действует на уже созданное | настраивать до `mount` |

## Связанные материалы

- [React: компоненты и JSX](../../../react/modules/01-components-and-jsx/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

## Источники

- [Creating a Vue Application](https://vuejs.org/guide/essentials/application.html)
- [Vite: Env Variables and Modes](https://vite.dev/guide/env-and-mode)
- [Vite: Static Asset Handling](https://vite.dev/guide/assets)
- [Application API](https://vuejs.org/api/application.html)
