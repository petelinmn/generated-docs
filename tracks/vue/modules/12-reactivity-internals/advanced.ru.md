---
title: "12 · Устройство реактивности: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Устройство реактивности: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## `computed`: ленивый и с памятью

`computed.ts`:

```ts
import { computed, ref, watchEffect } from 'vue'

const price = ref(5)
const expensive = computed(() => { console.log('  compute'); return price.value > 100 })
console.log('created')
console.log(expensive.value, expensive.value)

watchEffect(() => console.log('effect:', expensive.value), { flush: 'sync' })
price.value = 6
price.value = 200
```

```text
created
  compute
false false
effect: false
  compute
  compute
effect: true
```

- При создании ничего не вычислено.
- Два чтения — одно вычисление.
- `price` стал 6: `computed` пересчитан, но результат прежний (`false`), и эффект не запущен. Он сработал, лишь когда ответ сменился.

`computed` — и подписчик (на `price`), и источник (для эффекта). При записи он только помечается устаревшим, а считается при чтении.

## Очередь

`queue.ts`:

```ts
import { nextTick, ref, watch } from 'vue'

const count = ref(0)
watch(count, (now, before) => console.log(`watch: ${before} -> ${now}`))
watch(count, (now) => console.log('sync:', now), { flush: 'sync' })

count.value = 1
count.value = 2
count.value = 3
console.log('the code is over')
await nextTick()
```

```text
sync: 1
sync: 2
sync: 3
the code is over
watch: 0 -> 3
```

Три изменения подряд — обычный наблюдатель вызван один раз и видит начальное и конечное значения. Запись кладёт работу в очередь, очередь выполняется в микрозадаче после текущего кода. Одна и та же работа попадает в очередь один раз. Так же объединяются обновления страницы.

`flush: 'sync'` отключает очередь: пригодится для отладки и редких случаев, но на каждое изменение — отдельный вызов.

## Когда выполняется наблюдатель

```vue
<script setup lang="ts">
import { nextTick, onUpdated, ref, watch } from 'vue'

const text = ref('old')
const inDom = () => document.querySelector('p')?.textContent

watch(text, () => console.log('pre: ', inDom()))
watch(text, () => console.log('post:', inDom()), { flush: 'post' })
onUpdated(() => console.log('updated'))

async function change() {
  text.value = 'new'
  console.log('now: ', inDom())
  await nextTick()
  console.log('tick:', inDom())
}
</script>

<template><p>{{ text }}</p><button @click="change">Change</button></template>
```

```text
> click Change
now:  old
pre:  old
post: new
updated
tick: new
```

| Вариант | Когда | Что в DOM |
|---|---|---|
| `pre` (по умолчанию) | до обновления компонента-владельца | старое |
| `post` | после обновления | новое |
| `sync` | сразу при записи | старое |

Нужен размер или прокрутка нового содержимого — `flush: 'post'` или `await nextTick()`.

## Отладка

`debug.ts`:

```ts
import { reactive, watchEffect } from 'vue'

const cart = reactive({ price: 5, count: 1, note: '' })
watchEffect(() => console.log(cart.price * cart.count), {
  flush: 'sync',
  onTrack: (event) => console.log('track  ', event.type, event.key),
  onTrigger: (event) => console.log('trigger', event.type, event.key, event.oldValue, '->', event.newValue),
})
cart.note = 'x'
cart.count = 2
```

```text
track   get price
track   get count
5
trigger set count 1 -> 2
track   get price
track   get count
10
```

`onTrack` показывает, на что подписались, `onTrigger` — что вызвало повторный запуск. `note` не прочитан и ничего не вызвал. Эти параметры работают только при разработке. Те же параметры есть у `watch` и `computed`. Для компонента — `onRenderTracked` и `onRenderTriggered`, а общая картина — в Vue DevTools.

## Глубокая и неглубокая

`memory.ts`:

```ts
import { reactive, ref, shallowRef, triggerRef, watchEffect } from 'vue'

const big = Array.from({ length: 200_000 }, (_, id) => ({ id, price: id }))
const sum = (list: { price: number }[]) => list.reduce((total, item) => total + item.price, 0)
const timed = (name: string, work: () => void) => {
  const start = performance.now()
  work()
  return [name, performance.now() - start] as const
}
sum(big)
const [, plain] = timed('plain', () => sum(big))
const proxied = reactive(big)
const [, deep] = timed('deep', () => watchEffect(() => { sum(proxied) }, { flush: 'sync' }))
const shallow = shallowRef(big)
const [, flat] = timed('shallow', () => watchEffect(() => { sum(shallow.value) }, { flush: 'sync' }))
console.log('deep is at least 10 times slower than plain:', deep > plain * 10)
console.log('shallow is at least 10 times faster than deep:', flat * 10 < deep)

const list = shallowRef([1])
watchEffect(() => console.log('size', list.value.length), { flush: 'sync' })
list.value.push(2)
triggerRef(list)
console.log(ref(list) === list)
```

```text
deep is at least 10 times slower than plain: true
shallow is at least 10 times faster than deep: true
size 1
size 2
true
```

Чтение через proxy стоит вызова функции и записи подписки на каждое поле. Для больших списков, которые меняются целиком, — `shallowRef`: следит только за заменой `.value`. Изменили содержимое на месте — сообщите через `triggerRef`. Точные числа зависят от машины, поэтому в примере сравнивается порядок величин.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| запись в `computed` или побочные действия в нём | круг обновлений | `watch` |
| измерение DOM в обычном `watch` | старые размеры | `flush: 'post'` |
| экземпляр карты или графика в `ref` | медленно, ломается | `shallowRef`, `markRaw` |
| `deep: true` на большом объекте | полный обход | следить за нужным полем |
| `sync` «чтобы работало» | лишние вызовы | найти причину |

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [JavaScript: метапрограммирование](../../../javascript/modules/18-metaprogramming/overview.ru.md)

## Источники

- [Computed: Best Practices](https://vuejs.org/guide/essentials/computed.html#best-practices)
- [Callback Flush Timing](https://vuejs.org/guide/essentials/watchers.html#callback-flush-timing)
- [Reactivity Debugging](https://vuejs.org/guide/extras/reactivity-in-depth.html#reactivity-debugging)
