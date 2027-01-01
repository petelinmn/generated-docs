---
title: "12 · Устройство реактивности: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Устройство реактивности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [реактивность](../02-reactivity/overview.ru.md), [Proxy](../../../javascript/modules/18-metaprogramming/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

`count.value++` — и страница меняется. Откуда Vue знает, что обновить? Ответ умещается в сорок строк. После модуля читатель умеет:

- объяснить, как собирается подписка;
- написать упрощённую реактивность;
- понять, почему изменение не замечено.

## Модель: журнал в библиотеке

Берёте книгу — библиотекарь записывает ваше имя на её карточке. Вышло новое издание — он обзванивает всех, кто записан на карточке. Кто книгу не брал, звонка не получит. Если в следующий раз вы взяли другую книгу, запись переносится.

```mermaid
flowchart LR
  E["эффект выполняется"] -->|читает| G["get: записать эффект"]
  G --> S["список подписчиков свойства"]
  W["запись нового значения"] --> T["set: вызвать подписчиков"]
  S --> T
  T -->|запустить снова| E
```

Эффект — функция, которую нужно повторять при изменениях: отрисовка компонента, `watchEffect`, `computed`.

## Своя реактивность

`reactivity.ts`:

```ts
type Effect = { run: () => void; deps: Set<Set<Effect>> }
let active: Effect | undefined

function track(subs: Set<Effect>) {
  if (!active) return
  subs.add(active)
  active.deps.add(subs)
}
function trigger(subs: Set<Effect>) {
  for (const effect of [...subs]) effect.run()
}

export function ref<T>(value: T) {
  const subs = new Set<Effect>()
  return {
    get value() { track(subs); return value },
    set value(next: T) {
      if (Object.is(next, value)) return
      value = next
      trigger(subs)
    },
  }
}

export function reactive<T extends object>(target: T): T {
  const all = new Map<PropertyKey, Set<Effect>>()
  const subsOf = (key: PropertyKey) => {
    let subs = all.get(key)
    if (!subs) all.set(key, (subs = new Set()))
    return subs
  }
  return new Proxy(target, {
    get(object, key, receiver) {
      track(subsOf(key))
      return Reflect.get(object, key, receiver)
    },
    set(object, key, next, receiver) {
      const old = Reflect.get(object, key, receiver)
      const done = Reflect.set(object, key, next, receiver)
      if (!Object.is(old, next)) trigger(subsOf(key))
      return done
    },
  })
}

export function effect(work: () => void) {
  const self: Effect = {
    deps: new Set(),
    run() {
      self.deps.forEach((subs) => subs.delete(self))
      self.deps.clear()
      const outer = active
      active = self
      try { work() } finally { active = outer }
    },
  }
  self.run()
}
```

`main.ts`:

```ts
import { effect, reactive, ref } from './reactivity.ts'

const cart = reactive({ price: 5, note: '' })
const count = ref(1)
const discount = ref(false)

effect(() => console.log('total:', cart.price * count.value * (discount.value ? 0.9 : 1)))
count.value = 2
cart.note = 'call me'
cart.price = 6
count.value = 2
```

```text
total: 5
total: 10
total: 12
```

Три ключевых места:

1. **`active`** — кто выполняется сейчас. Перед запуском функции эффект записывает себя туда.
2. **`track`** — при чтении текущий эффект попадает в список подписчиков именно этого свойства.
3. **`trigger`** — при записи запускаются подписчики этого свойства.

В выводе три строки. Изменение `note` ничего не запустило: эффект его не читал. Последняя запись `count.value = 2` тоже: значение прежнее.

У `ref` перехват сделан через `get` и `set` свойства `value` — вот зачем нужен `.value`: обычную переменную JavaScript перехватить не даёт. У `reactive` — через `Proxy`, который перехватывает любое свойство.

## Подписка меняется

`branch.ts`:

```ts
import { ref, watchEffect } from 'vue'

const open = ref(false)
const text = ref('a')
watchEffect(() => console.log(open.value ? `open: ${text.value}` : 'closed'), { flush: 'sync' })

text.value = 'b'
open.value = true
text.value = 'c'
```

```text
closed
open: b
open: c
```

Пока `open` ложно, `text` не читался, и его изменение не замечено. Когда открыли, эффект прочитал `text` и подписался. Поэтому перед каждым запуском прежние подписки снимаются.

Отсюда правило: зависимость — то, что **прочитано во время выполнения**, а не то, что написано в коде.

## Почему «не обновилось»

| Код | Что случилось |
|---|---|
| `const { price } = reactive(…)` | прочитано один раз, дальше — обычное число |
| `let state = reactive(…); state = другое` | заменена переменная, а подписаны на прежний объект |
| чтение после `await` в `watchEffect` | эффект уже не «текущий» |
| изменён исходный объект, а не proxy | запись прошла мимо перехвата |

## Когда использовать

**Подходит** знание устройства: поиск причины, свои composables, большие данные.

**Не подходит, лучше взять другое:** писать свою реактивность в приложении — берите `vue` или отдельный пакет `@vue/reactivity`.

| | Vue | React | Angular и Solid |
|---|---|---|---|
| Как узнать об изменении | перехват чтения и записи | вызов `setState` | сигналы: те же чтение и запись |
| Что выполняется заново | компонент, читавший значение | компонент и его потомки | компонент или отдельный узел |
| Массив зависимостей | не нужен | нужен или React Compiler | не нужен |
| Изменять объект на месте | можно | нельзя | обычно нельзя |

## Попробуйте сами

<details>
<summary>В `tinyUse` запишите `discount.value = true`. Сколько строк добавится?</summary>


Одна: эффект читает `discount`, хотя сначала он был ложным.


</details>

<details>
<summary>Уберите из `ref` проверку `Object.is`. Что изменится?</summary>


Запись того же числа запустит эффект впустую.


</details>

<details>
<summary>Вложите в `cart` объект и измените его поле. Заметит ли наша реактивность?</summary>


Нет: перехвачен только верхний уровень. Vue оборачивает вложенные объекты в момент чтения.


</details>

## Ошибки новичка

- ❌ «Vue следит за переменными» → ✅ за чтением свойств.
- ❌ Деструктуризация `reactive` → ✅ `toRefs` или `ref`.
- ❌ Держать и исходный объект, и proxy → ✅ работать только с proxy.

## Итоги

- Чтение подписывает, запись оповещает.
- Подписки собираются при каждом запуске.
- `.value` нужен, чтобы было что перехватывать.

**Дальше:** отрисовка — тоже эффект. Что именно она делает и как ускорить — в [модуле 13](../13-rendering-and-performance/overview.ru.md).

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [JavaScript: метапрограммирование](../../../javascript/modules/18-metaprogramming/overview.ru.md)

## Источники

- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
- [MDN: Proxy](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Proxy)
