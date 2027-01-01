---
title: "02 · Реактивность: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Реактивность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Справочник

| Функция | Назначение |
|---|---|
| `ref`, `shallowRef` | значение; поверхностная версия следит только за `.value` |
| `reactive`, `shallowReactive` | объект; поверхностная версия — только за полями первого уровня |
| `readonly`, `shallowReadonly` | защита от записи с предупреждением |
| `computed` | формула; второй параметр — `onTrack`, `onTrigger` для отладки |
| `watch`, `watchEffect`, `watchPostEffect`, `watchSyncEffect` | наблюдатели; возвращают функцию остановки с `pause` и `resume` |
| `onWatcherCleanup` | уборка перед следующим запуском |
| `toRef`, `toRefs`, `toValue`, `unref` | связь с полем, единый доступ к `ref`, функции и значению |
| `isRef`, `isReactive`, `isProxy`, `isReadonly` | проверки |
| `toRaw`, `markRaw` | исходный объект; запрет превращения в прокси |
| `customRef`, `triggerRef` | своё поведение; принудительное уведомление |
| `effectScope`, `getCurrentScope`, `onScopeDispose` | группы эффектов |

## Большие данные: `shallowRef`

```vue
<script setup lang="ts">
import { markRaw, shallowRef, triggerRef } from 'vue'

const rows = shallowRef([{ id: 1, price: 100 }])
const chart = markRaw({ draw: () => 'picture' })   // a library object: never a proxy

function inside() {
  rows.value[0]!.price = 200                       // not noticed
}
function whole() {
  rows.value = [{ id: 1, price: 300 }]             // noticed
}
function force() {
  rows.value[0]!.price = 400
  triggerRef(rows)
}
</script>

<template>
  <p>{{ rows[0]!.price }} {{ chart.draw() }}</p>
  <button @click="inside">Inside</button>
  <button @click="whole">Whole</button>
  <button @click="force">Force</button>
</template>
```

```text
> click Inside
100 picture
> click Whole
300 picture
> click Force
400 picture
```

Глубокая реактивность оборачивает каждый вложенный объект при обращении. Для таблицы в десятки тысяч строк, которую заменяют целиком, это лишняя работа: `shallowRef` следит только за заменой. Экземпляры чужих классов (карты, графики) помечают `markRaw`: обёртка ломает закрытые поля и замедляет.

## Своё поведение: `customRef`

```vue
<script setup lang="ts">
import { customRef, watch } from 'vue'

function debouncedRef<T>(value: T, delay: number) {
  let timer: ReturnType<typeof setTimeout>
  return customRef<T>((track, trigger) => ({
    get() {
      track()
      return value
    },
    set(next) {
      clearTimeout(timer)
      timer = setTimeout(() => {
        value = next
        trigger()
      }, delay)
    },
  }))
}

const text = debouncedRef('', 30)
watch(text, (value) => console.log('search:', value))
</script>

<template>
  <input v-model="text">
</template>
```

```text
> type t
> type te
> type tea
search: tea
```

`track` запоминает читателя, `trigger` уведомляет. Три нажатия клавиш — один поиск.

## Области эффектов

`scope.ts`:

```ts
import { computed, effectScope, nextTick, ref, watch } from 'vue'

const count = ref(1)
const scope = effectScope()
const double = scope.run(() => {
  watch(count, (value) => console.log('watch:', value))
  return computed(() => count.value * 2)
})!

count.value = 2
await nextTick()
console.log('double:', double.value)
scope.stop()
count.value = 3
await nextTick()
console.log('after stop:', count.value)
```

```text
watch: 2
double: 4
after stop: 3
```

Наблюдатели внутри `setup` привязаны к компоненту и останавливаются вместе с ним. Вне компонента их останавливают вручную или собирают в `effectScope`. Так устроена Pinia. Наблюдатель, созданный в `setup` после `await` в обычной функции или в `setTimeout`, к компоненту не привязан и утечёт.

## Подвохи

`gotchas.ts`:

```ts
import { computed, isReactive, reactive, ref, toRaw } from 'vue'

const source = { name: 'tea' }
const proxy = reactive(source)
console.log(proxy === source, toRaw(proxy) === source, reactive(source) === proxy)

const list = ref([source])
console.log(list.value[0] === source, list.value.includes(source), isReactive(list.value[0]))

const sorted = ref([3, 1, 2])
const wrong = computed(() => sorted.value.sort())          // changes the source
console.log(wrong.value.join(), sorted.value.join())
const right = computed(() => [...sorted.value].sort((a, b) => b - a))
console.log(right.value.join(), sorted.value.join())

const now = computed(() => Date.now())
const first = now.value
await new Promise((resolve) => setTimeout(resolve, 20))
console.log('the time is cached:', now.value === first)
```

```text
false true true
false true true
1,2,3 1,2,3
3,2,1 1,2,3
the time is cached: true
```

- Прокси и исходный объект — разные значения для `===`. Методы массива `includes`, `indexOf` это учитывают.
- `sort` и `reverse` меняют массив на месте: в `computed` нужна копия `[...list]` или `toSorted` (в `tsconfig` понадобится `"lib": ["ES2023", "DOM"]`).
- `computed` хранит результат, даже если функция читает время или случайность.
- `computed` ленив: пока его не читают, функция не выполняется.
- С Vue 3.4 наблюдатели не запускаются, если `computed` пересчитался, но значение прежнее.

Глубже, про прокси и очередь обновлений, — [модуль 12](../12-reactivity-internals/overview.ru.md).

## Вопросы с собеседований

<details>
<summary>Чем `ref` отличается от `reactive`?</summary>


`ref` хранит любое значение в `.value`, его можно заменить целиком и передать в функцию. `reactive` — прокси объекта без `.value`, но без замены и с потерей связи при деструктуризации.


</details>

<details>
<summary>Почему нужен `.value`?</summary>


JavaScript не умеет следить за чтением переменной. Чтение свойства объекта перехватить можно.


</details>

<details>
<summary>`computed` или метод?</summary>


Метод выполняется при каждом рендеринге, `computed` — только при изменении источников.


</details>

<details>
<summary>`watch` или `watchEffect`?</summary>


`watch`: явные источники, прежнее значение, ленивый запуск. `watchEffect`: источники по чтению, запуск сразу.


</details>

<details>
<summary>Почему DOM не обновился сразу после присваивания?</summary>


Обновления объединяются и выполняются в микрозадаче. Ждать — `nextTick`.


</details>

<details>
<summary>Почему наблюдатель за объектом не сработал?</summary>


Для `ref` с объектом без `deep` отслеживается только замена, либо передано значение вместо функции.


</details>

<details>
<summary>Как избежать гонки запросов?</summary>


Отменять прошлый запрос через `AbortController` в `onWatcherCleanup` или сверять номер запроса.


</details>

<details>
<summary>Что делает `toValue`?</summary>


Возвращает значение из `ref`, функции или обычного значения. Нужен в composables, которые принимают любой из вариантов.


</details>

<details>
<summary>Когда `shallowRef`?</summary>


Большие неизменяемые данные, объекты внешних библиотек, оптимизация.


</details>

<details>
<summary>Чем реактивность Vue отличается от состояния React?</summary>


Vue отслеживает чтение и обновляет только зависимое. React перезапускает компонент целиком, а зависимости `useMemo` и `useEffect` перечисляют вручную.


</details>

## Чек-лист code review

- Производные значения — `computed`, а не `ref` с наблюдателем.
- В `computed` нет изменений, запросов и чтения DOM.
- Асинхронные наблюдатели отменяют прошлую работу.
- `deep` оправдан размером данных.
- `reactive` не деструктурирован и не заменён.
- Экземпляры библиотек не попадают в глубокую реактивность.
- Наблюдатели вне `setup` останавливаются.

## Связанные материалы

- [01 · Первое приложение](../01-first-app/overview.ru.md)
- [React: состояние и события](../../../react/modules/03-state-and-events/overview.ru.md)
- [RxJS](../../../rxjs/overview.ru.md)

## Источники

- [Reactivity API: Advanced](https://vuejs.org/api/reactivity-advanced.html)
- [Reactivity API: Utilities](https://vuejs.org/api/reactivity-utilities.html)
- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
