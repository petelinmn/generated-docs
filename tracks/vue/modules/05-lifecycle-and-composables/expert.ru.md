---
title: "05 · Жизненный цикл и composables: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 05 · Жизненный цикл и composables: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник хуков

| Хук | Когда |
|---|---|
| `onBeforeMount`, `onMounted` | до и после вставки элементов |
| `onBeforeUpdate`, `onUpdated` | до и после обновления DOM |
| `onBeforeUnmount`, `onUnmounted` | до и после удаления; в первом элементы ещё есть |
| `onActivated`, `onDeactivated` | показ и скрытие внутри `KeepAlive` |
| `onErrorCaptured` | ошибка у потомка |
| `onRenderTracked`, `onRenderTriggered` | отладка: что прочитано и что вызвало обновление; только в разработке |
| `onServerPrefetch` | ожидание данных при серверном рендеринге |
| `onScopeDispose` | уборка в composable, который может работать вне компонента |

Хуков «до создания» нет: их роль играет сам код `setup`. При серверном рендеринге `onMounted` и `onUnmounted` не вызываются.

## Перехват ошибок

`src/components/BrokenPart.vue`:

```vue
<script setup lang="ts">
defineProps<{ user: { name: string } | null }>()
</script>

<template>
  <p>{{ user!.name }}</p>
</template>
```

`src/components/ErrorBoundary.vue`:

```vue
<script setup lang="ts">
import { onErrorCaptured, ref } from 'vue'

const message = ref('')
onErrorCaptured((error) => {
  message.value = error.message
  return false                                     // the error goes no further
})
</script>

<template>
  <p v-if="message" role="alert">This block is broken: {{ message }}</p>
  <slot v-else />
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BrokenPart from './components/BrokenPart.vue'
import ErrorBoundary from './components/ErrorBoundary.vue'
</script>

<template>
  <h1>Shop</h1>
  <ErrorBoundary><BrokenPart :user="null" /></ErrorBoundary>
  <p>The rest of the page works</p>
</template>
```

```text
Shop
This block is broken: Cannot read properties of null (reading 'name')
The rest of the page works
```

Ошибка при выводе одного блока не разрушила страницу. `return false` останавливает всплытие; без него ошибку получит и `app.config.errorHandler`. Ошибки в `setTimeout` и в обещаниях, которые Vue не ждёт, сюда не попадают.

## Потерянный компонент

```vue
<script setup lang="ts">
import { onMounted } from 'vue'

async function init() {
  await Promise.resolve()
  onMounted(() => console.log('never called'))     // no current component any more
}
init()
</script>

<template><p>Ready</p></template>
```

```text
[Vue warn]: onMounted is called when there is no active component instance to be associated with. Lifecycle injection APIs can only be used during execution of setup(). If you are using async setup(), make sure to register lifecycle hooks before the first await statement.
Ready
```

Хуки находят компонент через «текущий экземпляр», а он известен только во время синхронного выполнения `setup`. Исключение — `await` на верхнем уровне `<script setup>`: компилятор восстанавливает экземпляр после него. Такой компонент становится асинхронным, и ему нужен родитель `<Suspense>` (экспериментальный).

## Ссылки на элементы в списке

`ref` внутри `v-for` даёт массив элементов, порядок в нём не гарантирован. Функция `:ref="(el) => …"` вызывается при появлении и с `null` при удалении. Для компонента `useTemplateRef` возвращает то, что открыто `defineExpose`.

До Vue 3.5 ссылку объявляли как `const input = ref(null)` с тем же именем, что в шаблоне; такой код работает.

## Вопросы с собеседований

<details>
<summary>Где загружать данные: в `setup` или `onMounted`?</summary>


Можно сразу в `setup`: раньше начнётся. `onMounted` нужен, если требуется DOM или код не должен выполняться на сервере.


</details>

<details>
<summary>В каком порядке срабатывает `mounted` у родителя и ребёнка?</summary>


Сначала у ребёнка.


</details>

<details>
<summary>Что убирать вручную?</summary>


Таймеры, обработчики `addEventListener`, подписки, соединения, экземпляры библиотек. Наблюдатели из `setup` снимаются сами.


</details>

<details>
<summary>Чем composable лучше примеси?</summary>


Видно, откуда пришло имя; нет конфликтов; можно передать аргументы и вызвать дважды.


</details>

<details>
<summary>Чем composable отличается от хука React?</summary>


Выполняется один раз, не зависит от порядка вызовов, не требует списков зависимостей. Но вызывать нужно синхронно в `setup`, если внутри есть хуки.


</details>

<details>
<summary>Почему элемент `null` сразу после изменения условия?</summary>


DOM обновляется в следующей микрозадаче: нужен `nextTick`.


</details>

<details>
<summary>Когда использовать `onUpdated`?</summary>


Почти никогда: для работы с DOM после любого обновления. Для конкретных данных — `watch` с `flush: 'post'`.


</details>

<details>
<summary>Как сделать границу ошибок?</summary>


Компонент с `onErrorCaptured`, который возвращает `false` и показывает запасную разметку.


</details>

<details>
<summary>Почему общее состояние в модуле опасно при SSR?</summary>


Модуль живёт дольше запроса, и данные одного посетителя увидит другой.


</details>

<details>
<summary>Как тестировать composable?</summary>


Без хуков — вызвать напрямую; с хуками — внутри маленького компонента.


</details>

## Чек-лист code review

- У каждой подписки есть отписка.
- Хуки вызваны синхронно.
- Composable принимает `ref` или функцию там, где аргумент меняется.
- Состояние модуля общее намеренно.
- DOM не трогают вне `onMounted` и обработчиков.
- `onUpdated` не меняет данные.
- Ненадёжные блоки закрыты границей ошибок.

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [04 · Компоненты](../04-components/overview.ru.md)
- [React: свои хуки](../../../react/modules/09-custom-hooks/overview.ru.md)

## Источники

- [Composition API: Lifecycle Hooks](https://vuejs.org/api/composition-api-lifecycle.html)
- [onErrorCaptured](https://vuejs.org/api/composition-api-lifecycle.html#onerrorcaptured)
- [Composition API: Helpers](https://vuejs.org/api/composition-api-helpers.html)
