---
title: "15 · Архитектура и безопасность: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Архитектура и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1,5 ч

## Данные как шаблон

`inject.ts`:

```ts
import { createSSRApp } from 'vue'
import { renderToString } from 'vue/server-renderer'

const userText = '{{ 6 * 7 }}'
console.log(await renderToString(createSSRApp({ template: `<p>${userText}</p>` })))
console.log(await renderToString(createSSRApp({ template: '<p>{{ text }}</p>', setup: () => ({ text: userText }) })))
```

```text
<p>42</p>
<p>{{ 6 * 7 }}</p>
```

В первом случае текст пользователя стал частью шаблона, и выражение из него выполнилось: `42`. На месте умножения может быть любой код. Это выполнение чужого кода, на сервере — особенно опасное. Во втором тот же текст — просто данные. Никогда не собирайте `template` из строк пользователя; по той же причине нельзя монтировать Vue поверх HTML, в который сервер вставил пользовательский текст. Участок с чужим текстом закрывают `v-pre`.

## Карта угроз

| Место | Угроза | Защита |
|---|---|---|
| `v-html`, `innerHTML` | XSS | очистка или отказ |
| `:href`, `:src`, `window.open` | `javascript:`, подмена адреса | список протоколов |
| `:style` из данных | наложение поверх кнопок | отдельные свойства |
| `:is` с именем из данных | любой компонент или тег | таблица разрешённых |
| `template` из данных | выполнение кода | не делать |
| переход по `?next=` | увод на чужой сайт | внутренний путь |
| состояние в HTML (SSR) | разрыв `</script>` | экранирование `<` |
| `postMessage` | чужие команды | проверка `origin` |
| пакеты npm | вредоносное обновление | lock-файл, `npm audit`, меньше пакетов |

**CSP** — второй рубеж: даже вставленный скрипт не запустится. Собранному приложению Vue `unsafe-eval` не нужен: он нужен только сборке с компилятором в браузере. Стили `:style` Vue задаёт через объект стилей элемента, и они политикой не блокируются.

**Токены.** Надёжнее cookie `HttpOnly`, `Secure`, `SameSite=Lax`: скрипт её не прочитает. Для входа через внешнего поставщика обмен кодом делает свой сервер (BFF), см. [identity](../../../identity/overview.ru.md).

## Границы, которые держатся

Договорённости забываются, поэтому правила импорта проверяет линтер: `eslint-plugin-boundaries`, `no-restricted-imports` или отдельные пакеты в рабочем пространстве. Суть — в упражнении 1.

Общее через всё приложение оформляют плагином:

`src/main.ts`:

```ts
import { createApp, h, inject, type InjectionKey, type Plugin } from 'vue'

type Flags = { isOn: (name: string) => boolean }
const flagsKey: InjectionKey<Flags> = Symbol('flags')
const flags: Plugin<[names: string[]]> = {
  install(app, names) {
    app.provide(flagsKey, { isOn: (name) => names.includes(name) })
  },
}
const useFlag = (name: string) => inject(flagsKey, { isOn: () => false }).isOn(name)

const App = { setup: () => { const on = useFlag('new-cart'); return () => h('p', on ? 'new cart' : 'old cart') } }
createApp(App).use(flags, ['new-cart']).mount('#app')
```

```text
new cart
```

Плагин кладёт зависимость в `provide`, а не в `globalProperties`: тип известен, в тесте легко подставить другую.

## Обновление большого приложения

- Options API и Composition API уживаются в одном проекте: переводят компонент за компонентом.
- С Vue 2 (поддержка закончена 31 декабря 2023 года): сборка `@vue/compat` предупреждает о каждом устаревшем приёме.
- Обновления — часто и понемногу; журнал изменений читают у `vue`, `vite`, `vue-router`, `pinia`.

## Разбор 1: поиск

`src/App.vue`:

```vue
<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'

const { query } = reactive({ query: '' })
const text = ref(query)
const list = ref<any>([])
onMounted(() => {
  setInterval(async () => {
    list.value = await (await fetch('/api/search?q=' + text.value)).json()
  }, 30)
})
</script>

<template>
  <input v-model="text">
  <p v-for="(item, index) in list" :key="index">{{ item.name }}</p>
</template>
```

```text
> type R&B
Set(1) { '?q=R&B' }
requests without typing: true
```

Замечания:

1. **Важно.** `setInterval` не остановлен и шлёт запросы без ввода. Нужен `watch` и уборка.
2. **Важно.** `'…?q=' + text`: «R&B» ушло как `q=R`, остальное стало другим параметром. Нужен `encodeURIComponent`.
3. **Важно.** Ответы могут прийти не по порядку; отмены нет.
4. **Важно.** Не проверен `response.ok`, сбой не показан.
5. Деструктуризация `reactive` теряет связь; здесь объект просто лишний.
6. `any` скрывает ошибки; ключ — номер вместо `id`.

Исправлено:

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

type Product = { id: number; name: string }
const text = ref('')
const list = ref<Product[]>([])
const failed = ref(false)

watch(text, (value, _old, onCleanup) => {
  const abort = new AbortController()
  const timer = setTimeout(async () => {
    try {
      const response = await fetch(`/api/search?q=${encodeURIComponent(value)}`, { signal: abort.signal })
      if (!response.ok) throw new Error(String(response.status))
      list.value = await response.json()
      failed.value = false
    } catch {
      if (!abort.signal.aborted) failed.value = true
    }
  }, 30)
  onCleanup(() => { clearTimeout(timer); abort.abort() })
})
</script>

<template>
  <input v-model="text" aria-label="Search">
  <p v-if="failed" role="alert">Search is unavailable</p>
  <p v-for="item in list" :key="item.id">{{ item.name }}</p>
</template>
```

```text
> type R
> type R&B
[ '?q=R%26B' ]
[R&B]
R&B tea
```

## Разбор 2: отзыв

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const props = withDefaults(defineProps<{ author?: string; site?: string; text?: string }>(), {
  author: 'Bob', site: 'javascript:alert(1)', text: 'Good *tea* <img src=x onerror=alert(1)>',
})
const html = ref(props.text.replace(/\*(.+?)\*/g, '<b>$1</b>'))
</script>

<template><a :href="site">{{ author }}</a><div v-html="html"></div></template>
```

```text
<a href="javascript:alert(1)">Bob</a><div>Good <b>tea</b> <img src="x" onerror="alert(1)"></div>
```

Замечания:

1. **Критично.** Текст пользователя попал в `v-html`: XSS.
2. **Критично.** `site` не проверен: `javascript:` в ссылке.
3. **Важно.** `ref(props.text…)` вычислен один раз: новый текст не покажется. Нужен `computed`.

Исправлено — без HTML вовсе:

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'

const { author = 'Bob', site = 'javascript:alert(1)', text = 'Good *tea* <img src=x onerror=alert(1)>' } =
  defineProps<{ author?: string; site?: string; text?: string }>()

const parts = computed(() => text.split(/\*(.+?)\*/g).map((part, index) => ({ part, bold: index % 2 === 1 })))
const link = computed(() => (/^https?:\/\//i.test(site) ? site : undefined))
</script>

<template>
  <a v-if="link" :href="link" rel="noopener nofollow">{{ author }}</a>
  <span v-else>{{ author }}</span>
  <div><template v-for="({ part, bold }, index) in parts" :key="index"><b v-if="bold">{{ part }}</b><template v-else>{{ part }}</template></template></div>
</template>
```

```text
<span>Bob</span><div>Good <b>tea</b> &lt;img src=x onerror=alert(1)&gt;</div>
```

Ключ из номера здесь верен: части не переставляются и не имеют состояния.

## Разбор 3: вход

`r3bad.ts`:

```ts
import { nextTick, ref, watch } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const storage = new Map<string, string>()
const useUser = defineStore('user', () => {
  const user = ref({ name: '', token: '', isAdmin: false })
  watch(user, (value) => storage.set('user', JSON.stringify(value)), { deep: true })
  const logout = () => { user.value.token = '' }
  return { user, logout }
})

setActivePinia(createPinia())
const store = useUser()
store.user = { name: 'Ann', token: 'secret', isAdmin: true }
await nextTick()
console.log(storage.get('user'))
store.logout()
console.log(store.user.isAdmin)
```

```text
{"name":"Ann","token":"secret","isAdmin":true}
true
```

Замечания:

1. **Критично.** Токен в хранилище браузера доступен любому скрипту. Сеанс — в cookie `HttpOnly`.
2. **Важно.** `isAdmin` читается из хранилища: его легко исправить руками. Роль — с сервера, проверка прав — тоже там.
3. **Важно.** После выхода остались имя и права.
4. Выход не сообщён серверу: сеанс жив.

Исправлено:

`r3good.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

type User = { name: string; roles: string[] }
type Session = { load: () => Promise<User | null>; end: () => Promise<void> }

const createUseUser = (session: Session) =>
  defineStore('user', () => {
    const user = ref<User | null>(null)
    const isAdmin = computed(() => user.value?.roles.includes('admin') ?? false)
    const load = async () => { user.value = await session.load() }
    const logout = async () => {
      await session.end()
      user.value = null
    }
    return { user, isAdmin, load, logout }
  })

setActivePinia(createPinia())
const useUser = createUseUser({ load: async () => ({ name: 'Ann', roles: ['admin'] }), end: async () => {} })
const store = useUser()
await store.load()
console.log(store.user?.name, store.isAdmin)
await store.logout()
console.log(store.user, store.isAdmin)
```

```text
Ann true
null false
```

Зависимость от сервера передана параметром, поэтому проверить хранилище можно без сети.

## Вопросы с собеседований

<details>
<summary>Как организовать большое приложение?</summary>


По областям с узким входом; зависимости вниз: страницы → области → общее; правила — без фреймворка.


</details>

<details>
<summary>Защищает ли Vue от XSS?</summary>


Текст и атрибуты экранирует. Не защищает `v-html`, адреса, шаблоны из данных и прямую работу с DOM.


</details>

<details>
<summary>Где хранить токен?</summary>


В cookie `HttpOnly`. `localStorage` доступен любому скрипту страницы.


</details>

<details>
<summary>Можно ли спрятать ключ API во фронтенде?</summary>


Нет. Запрос делает свой сервер.


</details>

<details>
<summary>Как обработать ошибки приложения?</summary>


Граница через `onErrorCaptured` для блока, `app.config.errorHandler` для журнала, события `window` для остального.


</details>

<details>
<summary>Что такое CSP?</summary>


Заголовок со списком разрешённых источников кода и ресурсов; ограничивает последствия XSS.


</details>

<details>
<summary>Как пережить выкладку с открытыми вкладками?</summary>


Хранить прежние файлы, обрабатывать `vite:preloadError`, перезагружать один раз.


</details>

<details>
<summary>Когда нужны микрофронтенды?</summary>


Когда командам необходим независимый выпуск. Цена — общие версии, размер, единый вид.


</details>

<details>
<summary>Composable, хранилище или обычная функция?</summary>


Функция — если нет состояния; composable — состояние компонента; хранилище — общее состояние.


</details>

<details>
<summary>Как защитить страницу администратора?</summary>


Сервер проверяет права на каждый запрос; охранник и скрытые кнопки — только удобство.


</details>

## Чек-лист code review

- Импорт из другой области — только через `index`.
- Правила проверяются тестом без Vue.
- Нет `v-html` без очистки; адреса проверены.
- Нет секретов в `VITE_…` и хранилище браузера.
- Сбой блока не роняет страницу и попадает в журнал.
- Права проверены на сервере.
- Новая зависимость нужна и поддерживается.

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: архитектура](../../../react/modules/16-architecture/overview.ru.md)
- [React: безопасность](../../../react/modules/15-security/overview.ru.md)
- [Веб-платформа: безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Vue: Security](https://vuejs.org/guide/best-practices/security.html)
- [OWASP: Cross Site Scripting Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [Vue 2 End of Life](https://v2.vuejs.org/eol/)
- [Vite: Load Error Handling](https://vite.dev/guide/build#load-error-handling)
