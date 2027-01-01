---
title: "13 · Rendering and performance"
lang: en
track: vue
kind: module
doc: overview
slug: 13-rendering-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Rendering and performance

🌐 [Русский](overview.ru.md) · **English**

> Measure first, then speed up. Most often the matter is not in Vue but in the size of files and the length of lists.

## In brief

The module is about how a template becomes a page, what runs again on a change and where speeding up pays off.

## Key ideas

- A template is compiled into a function, the function returns a description, Vue compares it with the former one.
- The component that read the changed data is updated and not the whole tree.
- The compiler marks the changeable places in advance.
- For a long list only the visible part is shown.
- The code of rare screens is loaded on demand.

## Minimal example

`mini.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

const source = '<p>Price: <b>{{ price }}</b></p>'
const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
console.log(code.slice(code.indexOf('return (')).replace(/\n}\s*$/, ''))
```

```text
return (_openBlock(), _createElementBlock("p", null, [
    _cache[0] || (_cache[0] = _createTextVNode("Price: ", -1 /* CACHED */)),
    _createElementVNode("b", null, _toDisplayString(_ctx.price), 1 /* TEXT */)
  ]))
```

## When to use it and when not

| Symptom | Tool |
|---|---|
| takes long to open | lazy loading, fewer libraries |
| scrolling a list is slow | a virtual list |
| typing responds with a delay | move out a component, `computed`, a delay |
| everything is fast | do nothing |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the way from a template to the page, what is updated and why |
| [2. Advanced](advanced.en.md) | stable props, `v-memo`, long lists, lazy loading |
| [3. Expert](expert.en.md) | compiler flags and blocks, comparing lists, Vapor Mode, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 13-rendering-and-performance level 5` |
| 6. Tests | not created yet — `/learn vue 13-rendering-and-performance level 6` |

## Related materials

- [12 · Reactivity internals](../12-reactivity-internals/overview.en.md)
- [React: performance](../../../react/modules/11-performance/overview.en.md)
- [Web platform: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)
