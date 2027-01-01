---
title: "Exercises: 08 · Shared state"
lang: en
track: vue
kind: module
doc: exercises
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Shared state

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Notifications

**Task:** a store of pop-up messages: show, close by hand, close by itself after a given time.

<details>
<summary>Hint</summary>


Every message has its own `id`, `setTimeout` calls `close`.


</details>

<details>
<summary>Solution</summary>


`ex1.ts`:

```ts
import { ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useToasts = defineStore('toasts', () => {
  const list = ref<{ id: number; text: string }[]>([])
  let last = 0
  function close(id: number) { list.value = list.value.filter((toast) => toast.id !== id) }
  function show(text: string, ms = 3000) {
    const id = ++last
    list.value.push({ id, text })
    setTimeout(close, ms, id)
    return id
  }
  return { list, show, close }
})

setActivePinia(createPinia())
const toasts = useToasts()
toasts.show('Saved', 20)
const id = toasts.show('Added to the cart', 1000)
console.log(toasts.list.map((toast) => toast.text))
await new Promise((resolve) => setTimeout(resolve, 40))
console.log(toasts.list.map((toast) => toast.text))
toasts.close(id)
console.log(toasts.list.length)
process.exit()
```

```text
[ 'Saved', 'Added to the cart' ]
[ 'Added to the cart' ]
0
```


</details>

## 2. A user session

**Task:** signing in, signing out, an administrator flag.

<details>
<summary>Hint</summary>


The role is a `computed` of the user.


</details>

<details>
<summary>Solution</summary>


`ex2.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

type User = { name: string; roles: string[] }
const login = async (name: string): Promise<User> => ({ name, roles: name === 'ann' ? ['admin'] : [] })

const useSession = defineStore('session', () => {
  const user = ref<User | null>(null)
  const isAdmin = computed(() => user.value?.roles.includes('admin') ?? false)
  async function signIn(name: string) { user.value = await login(name) }
  function signOut() { user.value = null }
  return { user, isAdmin, signIn, signOut }
})

setActivePinia(createPinia())
const session = useSession()
await session.signIn('ann')
console.log(session.user?.name, session.isAdmin)
session.signOut()
console.log(session.user, session.isAdmin)
```

```text
ann true
null false
```

The flag on the client is needed only by the interface: the server checks the rights.


</details>

## 3. Tabs

**Task:** `TabList` and `TabPanel` that find each other without props.

<details>
<summary>Hint</summary>


`TabList` gives the current tab and a registration function through `provide`.


</details>

<details>
<summary>Solution</summary>


`src/tabs.ts`:

```ts
import type { InjectionKey, Ref } from 'vue'

export const tabsKey: InjectionKey<{ current: Ref<string>; register: (name: string) => void }> = Symbol('tabs')
```

`src/TabList.vue`:

```vue
<script setup lang="ts">
import { provide, ref } from 'vue'
import { tabsKey } from './tabs'

const current = ref('')
const names = ref<string[]>([])
provide(tabsKey, {
  current,
  register: (name) => {
    names.value.push(name)
    current.value ||= name
  },
})
</script>

<template>
  <button v-for="name in names" :key="name" :disabled="name === current" @click="current = name">{{ name }}</button>
  <slot />
</template>
```

`src/TabPanel.vue`:

```vue
<script setup lang="ts">
import { inject } from 'vue'
import { tabsKey } from './tabs'

const props = defineProps<{ name: string }>()
const tabs = inject(tabsKey)
if (!tabs) throw new Error('TabPanel must be inside TabList')
tabs.register(props.name)
const { current } = tabs
</script>

<template><p v-if="current === name"><slot /></p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import TabList from './TabList.vue'
import TabPanel from './TabPanel.vue'
</script>

<template>
  <TabList>
    <TabPanel name="About">Green tea from Japan</TabPanel>
    <TabPanel name="Reviews">Two reviews</TabPanel>
  </TabList>
</template>
```

```text
(About, disabled) (Reviews)
Green tea from Japan
> click Reviews
(About) (Reviews, disabled)
Two reviews
```


</details>

## 4. Undo and redo

**Task:** a store of a text with "Undo" and "Redo".

<details>
<summary>Hint</summary>


Two stacks: the past and the future. A new edit clears the future.


</details>

<details>
<summary>Solution</summary>


`ex4.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useEditor = defineStore('editor', () => {
  const past = ref<string[]>([])
  const text = ref('')
  const future = ref<string[]>([])
  const canUndo = computed(() => past.value.length > 0)
  function write(next: string) {
    past.value.push(text.value)
    text.value = next
    future.value = []
  }
  function undo() {
    const previous = past.value.pop()
    if (previous === undefined) return
    future.value.push(text.value)
    text.value = previous
  }
  function redo() {
    const next = future.value.pop()
    if (next === undefined) return
    past.value.push(text.value)
    text.value = next
  }
  return { past, text, future, canUndo, write, undo, redo }
})

setActivePinia(createPinia())
const editor = useEditor()
editor.write('Tea'); editor.write('Green tea')
editor.undo(); console.log(editor.text)
editor.redo(); console.log(editor.text)
editor.undo(); editor.undo(); editor.undo(); console.log(JSON.stringify(editor.text), editor.canUndo)
```

```text
Tea
Green tea
"" false
```


</details>
