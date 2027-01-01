---
title: "09 · Данные с сервера: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Данные с сервера: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## `await` в `setup` и `Suspense`

`src/ReviewList.vue`:

```vue
<script setup lang="ts">
const response = await fetch('/api/reviews')
if (!response.ok) throw new Error(`Server answered ${response.status}`)
const reviews: string[] = await response.json()
</script>

<template><ul><li v-for="review in reviews" :key="review">{{ review }}</li></ul></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { onErrorCaptured, ref } from 'vue'
import ReviewList from './ReviewList.vue'

const failed = ref(false)
const attempt = ref(0)
onErrorCaptured(() => {
  failed.value = true
  return false
})
const retry = () => { failed.value = false; attempt.value++ }
</script>

<template>
  <p v-if="failed">Could not load <button @click="retry">Try again</button></p>
  <Suspense v-else :key="attempt">
    <ReviewList />
    <template #fallback>Loading reviews…</template>
  </Suspense>
</template>
```

```text
<Suspense> is an experimental feature and its API will likely change.
Loading reviews…
Could not load (Try again)
> click Try again
Loading reviews…
• Good tea
```

Компонент с `await` верхнего уровня — асинхронный: его показывает ближайший `Suspense`, а до готовности — запасное содержимое. Ошибку ловит `onErrorCaptured` у предка. Сначала выводится предупреждение: `Suspense` по-прежнему помечен экспериментальным и может измениться.

Ограничения: `Suspense` ждёт первого показа; при смене props такой компонент сам заново не загрузится — нужен `key`. Вне Nuxt чаще берут явные состояния.

## Где и когда загружать

| Стратегия | Плюс | Минус |
|---|---|---|
| в компоненте после показа | экран меняется сразу | риск лесенки |
| в охраннике до перехода | нет промежуточного экрана | переход «зависает» |
| заранее, при наведении на ссылку | кажется мгновенным | лишние запросы |
| на сервере | готовый HTML | нужен сервер |

## Повторы

`retry.ts`:

```ts
async function withRetry<T>(work: () => Promise<T>, times = 3, pause = 20): Promise<T> {
  for (let attempt = 1; ; attempt++) {
    try {
      return await work()
    } catch (error) {
      if (attempt === times || (error as { status?: number }).status === 404) throw error
      await new Promise((resolve) => setTimeout(resolve, pause * 2 ** (attempt - 1)))
    }
  }
}

let calls = 0
console.log(await withRetry(async () => {
  if (++calls < 3) throw new Error('503')
  return `done after ${calls} calls`
}))
```

```text
done after 3 calls
```

- Паузы растут, чтобы не добить перегруженный сервер; в настоящем коде к ним добавляют случайную часть.
- Ошибки 4xx повторять бессмысленно.
- Повторять без опаски можно только безвредные при повторе запросы: чтение, замену, удаление. Создание заказа — с ключом идемпотентности.

## TanStack Query: справочник

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `staleTime` | 0 | сколько данные свежие |
| `gcTime` | 5 минут | сколько хранить неиспользуемые |
| `retry` | 3 | повторы при сбое |
| `refetchOnWindowFocus` | да | обновлять устаревшее при возврате во вкладку |
| `enabled` | да | запускать ли; удобно для зависимых запросов |
| `placeholderData: keepPreviousData` | — | прежняя страница, пока грузится новая |
| `select` | — | выбрать часть ответа |

Состояний два: `status` — есть ли данные, `fetchStatus` — идёт ли запрос. При фоновом обновлении данные есть, и запрос идёт.

## Подвохи

- **Зависимости после `await`** в `watchEffect` не отслеживаются.
- **Хук или composable после `await`** в обычной `async setup()` теряет компонент; `<script setup>` восстанавливает его только после `await` верхнего уровня.
- **Тело ответа читается один раз:** второй `response.json()` — ошибка.
- **Отмена не отменяет работу сервера:** заказ мог быть создан.
- **`AbortSignal.timeout(5000)`** задаёт предел ожидания: у `fetch` своего нет.
- **Кеш содержит чужие данные после выхода:** вызывайте `queryClient.clear()`.

## Вопросы с собеседований

<details>
<summary>Какие состояния есть у запроса?</summary>


Загрузка, ошибка, пусто, данные; ещё — фоновое обновление при имеющихся данных.


</details>

<details>
<summary>Как избежать гонки ответов?</summary>


Отменить прежний запрос через `AbortController` или игнорировать ответ, если он не последний.


</details>

<details>
<summary>Почему `fetch` не упал на 500?</summary>


Промис отклоняется только при сбое сети или отмене. Код проверяют через `response.ok`.


</details>

<details>
<summary>Чем данные сервера отличаются от состояния интерфейса?</summary>


Владелец — сервер: копия устаревает, её меняют другие. Нужны срок годности и обновление.


</details>

<details>
<summary>Что такое `staleTime`?</summary>


Время, в течение которого данные считаются свежими и не запрашиваются повторно.


</details>

<details>
<summary>Что входит в ключ запроса?</summary>


Всё, от чего зависит ответ: имя ресурса, `id`, фильтры, страница.


</details>

<details>
<summary>Зачем `invalidateQueries`?</summary>


Помечает данные устаревшими после изменения; используемые загружаются заново.


</details>

<details>
<summary>Как работает `Suspense`?</summary>


Ждёт асинхронных потомков и показывает запасное содержимое. Функция экспериментальная.


</details>

<details>
<summary>Как сократить время загрузки страницы с тремя запросами?</summary>


Запустить независимые вместе, объединить на сервере, загрузить заранее, отрисовать на сервере.


</details>

<details>
<summary>Когда нельзя повторять запрос автоматически?</summary>


Когда повтор меняет результат: создание, оплата — без ключа идемпотентности.


</details>

## Чек-лист code review

- Проверен `response.ok`.
- Показаны все четыре исхода, есть «ещё раз».
- Прежний запрос отменяется.
- Независимые запросы идут вместе.
- В ключе кеша все параметры.
- После изменения данные обновляются.
- Важный ответ проверен схемой.

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.ru.md)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [Suspense](https://vuejs.org/guide/built-ins/suspense.html)
- [TanStack Query: Queries](https://tanstack.com/query/latest/docs/framework/vue/guides/queries)
- [MDN: AbortSignal.timeout](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
