---
title: "15 · Архитектура и безопасность: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Архитектура и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Одна дверь к серверу

`http.ts`:

```ts
export class ApiError extends Error {
  readonly status: number
  constructor(status: number) {
    super(`Server answered ${status}`)
    this.status = status
  }
}

export function createApi(options: { base: string; onSignedOut: () => void; fetch?: typeof fetch }) {
  const send = options.fetch ?? fetch
  return async function request<T>(path: string, check: (data: unknown) => T, init: RequestInit = {}): Promise<T> {
    const response = await send(options.base + path, {
      credentials: 'same-origin',
      signal: AbortSignal.timeout(10_000),
      ...init,
      headers: { Accept: 'application/json', 'X-Requested-With': 'shop', ...init.headers },
    })
    if (response.status === 401) options.onSignedOut()
    if (!response.ok) throw new ApiError(response.status)
    return check(await response.json())
  }
}

const isName = (data: unknown) => {
  if (typeof data === 'object' && data && 'name' in data && typeof data.name === 'string') return data.name
  throw new TypeError('Unexpected answer')
}
const answers: Record<string, Response> = {
  '/api/me': Response.json({ name: 'Ann' }),
  '/api/orders': new Response(null, { status: 401 }),
  '/api/old': Response.json({ title: 'Ann' }),
}
const request = createApi({
  base: '/api',
  onSignedOut: () => console.log('go to the sign-in page'),
  fetch: async (url) => answers[String(url)]!,
})
console.log(await request('/me', isName))
for (const path of ['/orders', '/old']) await request(path, isName).catch((error: Error) => console.log(error.message))
```

```text
Ann
go to the sign-in page
Server answered 401
Unexpected answer
```

Все запросы идут через одну функцию: предел ожидания, ошибка по коду ответа, реакция на истёкший вход, проверка формы ответа. Компоненты знают только «получить заказы». Ответ `/old` имел другую форму — ошибка возникла здесь, а не где-то в шаблоне.

`credentials: 'same-origin'` отправляет cookie сеанса своему сайту. Особый заголовок помогает от подделки межсайтовых запросов (CSRF) вместе с проверкой на сервере и `SameSite` у cookie.

## Сбой одного блока

`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'

const app = createApp(App)
app.config.errorHandler = (error, _instance, info) => {
  console.log('report:', (error as Error).message, '|', info)
}
app.mount('#app')
```

`src/ErrorBoundary.vue`:

```vue
<script setup lang="ts">
import { onErrorCaptured, ref } from 'vue'

const failed = ref(false)
onErrorCaptured(() => { failed.value = true })
</script>

<template>
  <p v-if="failed">This block is unavailable <button @click="failed = false">Try again</button></p>
  <slot v-else />
</template>
```

`src/BrokenReviews.vue`:

```vue
<script setup lang="ts">
const reviews = null as unknown as string[]
</script>

<template><p>{{ reviews.length }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BrokenReviews from './BrokenReviews.vue'
import ErrorBoundary from './ErrorBoundary.vue'

const buy = () => { throw new Error('no connection') }
</script>

<template>
  <h1>Tea</h1>
  <button @click="buy">Buy</button>
  <ErrorBoundary><BrokenReviews /></ErrorBoundary>
</template>
```

```text
report: Cannot read properties of null (reading 'length') | render function
Tea
(Buy)
This block is unavailable (Try again)
> click Buy
report: no connection | native event handler
```

Отзывы сломались, но товар и покупка на месте. `onErrorCaptured` не вернул `false`, поэтому ошибка дошла и до общего обработчика — там её отправляют в журнал. В рабочей сборке вместо описания места придёт ссылка на код ошибки. Ошибки вне Vue (`setTimeout`, промисы без обработки) ловят события `error` и `unhandledrejection` у `window`.

## Разметка и ссылки от пользователя

`src/safe.ts`:

```ts
import DOMPurify from 'dompurify'

export const safeHtml = (html: string) =>
  DOMPurify.sanitize(html, { ALLOWED_TAGS: ['b', 'i', 'a', 'p', 'ul', 'li'], ALLOWED_ATTR: ['href'] })

export function safeUrl(text: string): string | undefined {
  try {
    const url = new URL(text, window.location.origin)
    return ['https:', 'http:', 'mailto:'].includes(url.protocol) ? url.href : undefined
  } catch {
    return undefined
  }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'
import { safeHtml, safeUrl } from './safe'

const review = '<b>Good tea</b><img src="x" onerror="alert(1)"><a href="javascript:alert(1)">more</a>'
const html = computed(() => safeHtml(review))
const links = ['javascript:alert(1)', 'https://example.com/tea', '/products/1']
</script>

<template>
  <p v-html="html"></p>
  <a v-for="link in links" :key="link" :href="safeUrl(link)" rel="noopener">author</a>
</template>
```

```text
<p><b>Good tea</b><a>more</a></p><a rel="noopener">author</a><a href="https://example.com/tea" rel="noopener">author</a><a href="http://localhost:5173/products/1" rel="noopener">author</a>
```

- DOMPurify оставил только разрешённые теги; `onerror` и `javascript:` пропали.
- `safeUrl` разбирает адрес и сверяет протокол со списком разрешённых: чёрный список обойдут, например, пробелом или регистром.
- Очищают перед показом, а не только при сохранении: в базе могут лежать старые записи.

Лучше всего обойтись без HTML: хранить Markdown или данные и рисовать своими компонентами.

## Настройки и сборка

- `VITE_…` подставляется при сборке; один образ на все среды — значит, адрес API берётся из файла, который сервер отдаёт рядом, или запросы идут на свой домен.
- Имена файлов в `assets/` содержат отпечаток содержимого: их хранят в кеше год, а `index.html` — проверяют каждый раз.
- Карты кода (source maps) отправляют в систему журналов, но не выкладывают.

```nginx
server {
  root /usr/share/nginx/html;

  add_header Content-Security-Policy "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'self'; frame-ancestors 'none'" always;
  add_header X-Content-Type-Options "nosniff" always;

  location / {
    try_files $uri $uri/ /index.html;
    add_header Cache-Control "no-cache";
    add_header Content-Security-Policy "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'self'; frame-ancestors 'none'" always;
    add_header X-Content-Type-Options "nosniff" always;
  }
  location /assets/ {
    add_header Cache-Control "public, max-age=31536000, immutable";
    add_header X-Content-Type-Options "nosniff" always;
  }
}
```

> ⚠️ Проверить: конфигурация nginx приведена без запуска.

Заголовки повторены в `location`: собственный `add_header` внутри блока отменяет унаследованные.

После выкладки у открытой вкладки остаются ссылки на старые файлы, и ленивая страница не загрузится. Vite сообщает об этом событием `vite:preloadError` — см. упражнение 4. Помогает и хранение прежних файлов несколько дней.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| папка `utils` на всё | свалка | функция в своей области |
| область импортирует внутренности другой | круговые зависимости | `index.ts` и страница |
| `fetch` в каждом компоненте | разная обработка ошибок | один слой запросов |
| токен в `localStorage` | кража через XSS | cookie `HttpOnly` |
| кеш `index.html` на год | никто не увидит новую версию | `no-cache` |

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: архитектура](../../../react/modules/16-architecture/overview.ru.md)
- [React: безопасность](../../../react/modules/15-security/overview.ru.md)
- [Веб-платформа: безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Application API: app.config.errorHandler](https://vuejs.org/api/application.html#app-config-errorhandler)
- [DOMPurify](https://github.com/cure53/DOMPurify)
- [Vite: Building for Production](https://vite.dev/guide/build)
- [nginx: add_header](https://nginx.org/en/docs/http/ngx_http_headers_module.html)
