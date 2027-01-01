---
title: "10 · TypeScript: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Что делает компилятор из типа props

`compiled.ts`:

```ts
import { compileScript, parse } from 'vue/compiler-sfc'

const source = `<script setup lang="ts">
type Kind = 'new' | 'sale'
const { price = 5 } = defineProps<{ name: string; price?: number; kind?: Kind | null; open?: boolean }>()
console.log(price)
</script>`
const { descriptor } = parse(source, { filename: 'Card.vue' })
const { content } = compileScript(descriptor, { id: 'card' })
console.log(content.match(/ {2}props: \{[\s\S]*?\n {2}\},/)?.[0])
console.log(content.match(/console.log\(.*\)/)?.[0])
```

```text
  props: {
    name: { type: String, required: true },
    price: { type: Number, required: false, default: 5 },
    kind: { type: [String, null], required: false },
    open: { type: Boolean, required: false }
  },
console.log(__props.price)
```

Компилятор Vue читает тип как текст и строит из него описание для времени работы: `String`, `Number`, обязательность, значение по умолчанию. Отсюда следствия:

- деструктурированное `price` превращается в `__props.price` и остаётся реактивным;
- объединения строк становятся просто `String`: допустимые значения во время работы не проверяются;
- `Boolean` получает особое правило: отсутствующий prop — `false`, а не `undefined`;
- типы из других файлов проекта поддерживаются, сложные условные типы для всего объекта props — нет.

## Инструменты типов

`src/PriceTag.vue`:

```vue
<script setup lang="ts">
defineProps<{ value: number; currency: '€' | '$' }>()
defineEmits<{ change: [value: number] }>()
defineExpose({ blink: () => console.log('blink') })
</script>

<template><b>{{ value }} {{ currency }}</b></template>
```

`src/types.ts`:

```ts
import type { ComponentProps, ComponentEmit, ComponentExposed } from 'vue-component-type-helpers'
import PriceTag from './PriceTag.vue'

type Props = ComponentProps<typeof PriceTag>
type Exposed = ComponentExposed<typeof PriceTag>

export const props: Props = { value: 5, currency: '€' }
export const blink: Exposed['blink'] = () => console.log('blink')
export type Emit = ComponentEmit<typeof PriceTag>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useTemplateRef } from 'vue'
import PriceTag from './PriceTag.vue'
import { props } from './types'

const tag = useTemplateRef('tag')
</script>

<template>
  <PriceTag ref="tag" v-bind="props" />
  <button @click="tag?.blink()">Blink</button>
</template>
```

```text
5 € (Blink)
> click Blink
blink
```

| Тип | Что даёт |
|---|---|
| `ComponentProps<typeof C>` | props компонента (пакет `vue-component-type-helpers`) |
| `ComponentExposed<typeof C>` | что отдано через `defineExpose`, и для обобщённых |
| `InstanceType<typeof C>` | экземпляр обычного компонента |
| `InjectionKey<T>` | тип для `provide` и `inject` |
| `PropType<T>` | тип prop в форме с объектом |
| `MaybeRef`, `MaybeRefOrGetter` | параметры composables |
| `HTMLAttributes` и другие | атрибуты элементов для обёрток |
| `GlobalComponents` (расширение) | компоненты, зарегистрированные глобально |

## Настройка проекта

| Параметр | Зачем |
|---|---|
| `strict: true` | без него `null` не проверяется |
| `noUncheckedIndexedAccess` | `list[0]` может быть `undefined` |
| `isolatedModules`, `verbatimModuleSyntax` | файлы собираются по одному, `import type` обязателен |
| `moduleResolution: "bundler"` | разрешение импортов, как у Vite |
| `vueCompilerOptions.strictTemplates` | ошибка на неизвестные компоненты и атрибуты |

`vue-tsc` — обёртка над `tsc`: превращает каждый `.vue` в виртуальный файл TypeScript, где шаблон становится выражениями, и переводит номера строк обратно.

## Подвохи

- **`reactive<T>()` с обобщением** не рекомендуется: тип результата с развёрнутыми `ref` отличается. Пишите `const form: Form = reactive(…)`.
- **`withDefaults` и деструктуризация** — два способа задать значения по умолчанию; с Vue 3.5 проще второй.
- **`defineEmits` с `any`** отключает проверку слушателей.
- **`ref(null)`** выводится как `Ref<null>`: нужен `ref<User | null>(null)`.
- **Обобщённый компонент и `InstanceType`** не дружат: берите `ComponentExposed`.
- **Тип, объявленный в `<script setup>`,** экспортировать можно, значение — нет: для него нужен обычный `<script>`.

## Вопросы с собеседований

<details>
<summary>Проверяет ли Vite типы?</summary>


Нет, только удаляет. Проверяет `vue-tsc`.


</details>

<details>
<summary>Чем `defineProps<T>()` отличается от объекта с `type`?</summary>


Описание во время работы строится из типа; нет дублирования, но нет и собственных проверок `validator`.


</details>

<details>
<summary>Как сделать обобщённый компонент?</summary>


`<script setup lang="ts" generic="T">`; параметр выводится из props.


</details>

<details>
<summary>Как описать props, зависящие друг от друга?</summary>


Размеченным объединением с общим полем.


</details>

<details>
<summary>Почему в `ref([])` нельзя добавить товар?</summary>


Тип выведен как `never[]`. Нужен явный параметр.


</details>

<details>
<summary>Как типизировать событие?</summary>


`defineEmits<{ buy: [id: number] }>()`: имя и кортеж данных.


</details>

<details>
<summary>Гарантирует ли тип, что сервер прислал верные данные?</summary>


Нет. Нужна проверка схемой на границе.


</details>

<details>
<summary>Чем `unknown` лучше `any`?</summary>


Значение нельзя использовать без проверки, а `any` отключает проверку и дальше по коду.


</details>

<details>
<summary>Как типизировать `inject`?</summary>


Ключом `InjectionKey<T>`; результат `T | undefined`, пока нет значения по умолчанию.


</details>

<details>
<summary>Почему boolean prop без значения равен `false`?</summary>


Так Vue приводит логические props: отсутствие — `false`, атрибут без значения — `true`.


</details>

## Чек-лист code review

- Нет `any` и лишних `as`.
- Props и события описаны типами.
- Варианты выражены объединением.
- Данные снаружи проходят схему.
- `vue-tsc` выполняется в сборке.
- Типы сервера генерируются.
- `strict` и `noUncheckedIndexedAccess` включены.

## Связанные материалы

- [04 · Компоненты](../04-components/overview.ru.md)
- [TypeScript: обобщения](../../../typescript/modules/06-generics/overview.ru.md)
- [TypeScript: ошибки и проверка данных](../../../typescript/modules/13-errors-and-validation/overview.ru.md)

## Источники

- [`script setup`: type-only props](https://vuejs.org/api/sfc-script-setup.html#type-only-props-emit-declarations)
- [Utility Types](https://vuejs.org/api/utility-types.html)
- [Vue language tools](https://github.com/vuejs/language-tools)
