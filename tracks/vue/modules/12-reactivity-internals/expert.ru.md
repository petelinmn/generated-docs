---
title: "12 · Устройство реактивности: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Устройство реактивности: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Что сложнее, чем в упрощённой версии

| Часть | В настоящем Vue |
|---|---|
| хранение подписок | `WeakMap` от объекта к карте свойств: объект не удерживается в памяти |
| связь источника и подписчика | узел, который входит сразу в два двусвязных списка; при повторном запуске узлы переиспользуются |
| проверка «устарело ли» | счётчик версий у источника; общий счётчик позволяет `computed` сразу понять, что ничего не менялось |
| вложенные объекты | оборачиваются при чтении, обёртка запоминается |
| массивы | особые версии `push`, `includes`, `map` и других методов |
| `Map`, `Set` | перехват методов, а не свойств |
| перебор ключей | отдельная подписка «состав объекта» |

Списки и версии появились в Vue 3.5. В версии 3.6, которая пока готовится к выпуску, ядро переписано по образцу библиотеки alien-signals; поведение для приложения то же.

Порядок очереди: наблюдатели `pre` → отрисовка от родителей к детям (по возрастанию номера компонента) → `post` и хуки `updated`. Если обновление вызывает само себя больше ста раз, Vue останавливается с предупреждением «Maximum recursive updates exceeded».

## Пределы proxy

`limits.ts`:

```ts
import { isReactive, markRaw, reactive, readonly, shallowReactive, toRaw } from 'vue'

const source = { list: [{ id: 1 }], chart: markRaw({ draw() {} }) }
const state = reactive(source)
console.log(state === source, toRaw(state) === source, reactive(source) === state)
console.log(isReactive(state.list), isReactive(state.chart), isReactive(shallowReactive(source).list))
console.log(state.list.includes(source.list[0]!), state.list[0] === source.list[0])

const date = reactive({ at: new Date(0) })
console.log(date.at.getTime(), isReactive(date.at))

class Counter { #n = 0; add() { return ++this.#n } }
try { reactive(new Counter()).add() } catch (error) { console.log((error as Error).name) }
// @ts-expect-error writing is forbidden
readonly(state).list = []
```

```text
false true true
true false false
true false
0 false
TypeError
```

- Proxy не равен исходному объекту, но один объект всегда получает одну обёртку.
- `markRaw` исключает объект из обёртывания, `shallowReactive` не трогает вложенные.
- `includes` находит и исходный элемент — метод массива переделан; прямое `===` уже нет.
- `Date` остаётся обычным: вызов `setHours` никого не оповестит. Заменяйте дату целиком.
- Класс с приватным полем `#n` через proxy не работает: поле есть у исходного объекта, а не у обёртки.
- Запись в `readonly` — предупреждение при разработке.

## Своя ссылка

`custom.ts`:

```ts
import { customRef, watchEffect } from 'vue'

function debouncedRef<T>(value: T, pause: number) {
  let timer: ReturnType<typeof setTimeout> | undefined
  return customRef<T>((track, trigger) => ({
    get() { track(); return value },
    set(next) {
      clearTimeout(timer)
      timer = setTimeout(() => { value = next; trigger() }, pause)
    },
  }))
}

const text = debouncedRef('', 20)
watchEffect(() => console.log('search:', JSON.stringify(text.value)))
text.value = 't'
text.value = 'te'
text.value = 'tea'
await new Promise((resolve) => setTimeout(resolve, 50))
```

```text
search: ""
search: "tea"
```

`customRef` отдаёт управление: когда подписать и когда оповестить. Три записи — одно оповещение после паузы.

## Область эффектов

`scope.ts`:

```ts
import { effectScope, onScopeDispose, ref, watchEffect } from 'vue'

const count = ref(0)
const scope = effectScope()
scope.run(() => {
  watchEffect(() => console.log('first', count.value), { flush: 'sync' })
  watchEffect(() => console.log('second', count.value), { flush: 'sync' })
  onScopeDispose(() => console.log('cleaned'))
})
count.value = 1
scope.stop()
count.value = 2
```

```text
first 0
second 0
first 1
second 1
cleaned
```

У каждого компонента есть такая область: `watch`, `computed` и `watchEffect`, созданные в `setup`, останавливаются вместе с ним. Созданные позже, в `setTimeout` или после `await` в обычной функции, — нет, их останавливают вручную.

## Справочник

| Функция | Назначение |
|---|---|
| `toRaw` | исходный объект |
| `markRaw` | никогда не оборачивать |
| `shallowRef`, `shallowReactive`, `shallowReadonly` | только верхний уровень |
| `triggerRef` | оповестить вручную |
| `customRef` | своё чтение и запись |
| `effectScope`, `getCurrentScope`, `onScopeDispose` | группы эффектов и уборка |
| `onWatcherCleanup` (3.5) | уборка перед повторным запуском |
| `watch(…, { once, deep: 2 })` | один раз; глубина числом |
| `handle.pause()`, `resume()` | приостановить наблюдатель |

## Вопросы с собеседований

<details>
<summary>Как Vue узаёт, что обновить?</summary>


Во время отрисовки чтение свойств подписывает компонент; запись запускает подписчиков.


</details>

<details>
<summary>Зачем `ref`, если есть `reactive`?</summary>


Примитив перехватить нельзя, нужна обёртка с `value`. Кроме того, `ref` можно заменить целиком и передать.


</details>

<details>
<summary>Почему деструктуризация `reactive` ломает реактивность?</summary>


Чтение произошло один раз; переменная хранит значение, а не доступ к свойству.


</details>

<details>
<summary>Чем Vue 3 отличается от Vue 2 в реактивности?</summary>


`Proxy` вместо `Object.defineProperty`: видны новые и удалённые свойства, индексы массива, `Map` и `Set`; обёртывание ленивое.


</details>

<details>
<summary>Как работает `computed`?</summary>


Запоминает результат, помечается устаревшим при изменении источника, пересчитывается при чтении.


</details>

<details>
<summary>Что такое `nextTick`?</summary>


Промис, который выполняется после очередной обработки очереди, когда DOM обновлён.


</details>

<details>
<summary>Почему изменение данных три раза рисует страницу один раз?</summary>


Работа отрисовки ставится в очередь однократно и выполняется в микрозадаче.


</details>

<details>
<summary>Когда нужен `shallowRef`?</summary>


Большие данные, которые заменяются целиком, и объекты чужих библиотек.


</details>

<details>
<summary>Почему `state.list[0] === item` ложно?</summary>


Слева обёртка, справа исходный объект. Сравнивайте `id` или `toRaw`.


</details>

<details>
<summary>Когда наблюдатель не остановится сам?</summary>


Если создан вне области компонента: асинхронно или на уровне модуля.


</details>

## Чек-лист code review

- В `computed` нет побочных действий.
- `watch` не заменяет `computed`.
- Чужие экземпляры — в `shallowRef` или `markRaw`.
- `deep` — только при необходимости.
- Исходный объект не меняется в обход proxy.
- Асинхронно созданные наблюдатели останавливаются.
- Сравнение объектов — по `id`.

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [JavaScript: метапрограммирование](../../../javascript/modules/18-metaprogramming/overview.ru.md)

## Источники

- [Reactivity API: Advanced](https://vuejs.org/api/reactivity-advanced.html)
- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
- [vuejs/core: dep.ts](https://github.com/vuejs/core/blob/main/packages/reactivity/src/dep.ts)
- [Announcing Vue 3.5](https://blog.vuejs.org/posts/vue-3-5)
