---
title: "Animations and transitions: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Animations and transitions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Web Animations API

```js
const anim = dot.animate([{ transform: 'translateX(0)' }, { transform: 'translateX(100px)' }], { duration: 100, fill: 'forwards' });
anim.finished.then(() => console.log('WAAPI done ' + getComputedStyle(dot).transform));
```

```text
WAAPI done matrix(1, 0, 0, 1, 100, 0)
```

Values can be computed on the fly. `fill: 'forwards'` holds the end; to fix the style and release the animation call `commitStyles()` and `cancel()`.

## Changes within one task

```js
box.style.display = 'none'; box.classList.remove('wide'); box.style.display = '';
console.log('from display:none animations=' + box.getAnimations().length);
```

```text
from display:none animations=1
```

The browser did not see `display: none`: styles were not computed between the statements. To it the width simply changed from 300 to 100, and a transition began.

## Appearing and disappearing

```css
.toast {
  transition: opacity 200ms, display 200ms allow-discrete, overlay 200ms allow-discrete;
  opacity: 0; display: none;
}
.toast.open { opacity: 1; display: block; @starting-style { opacity: 0; } }
```

`@starting-style` sets the state an appearing element starts from; `allow-discrete` postpones the `display` switch until the disappearance ends.

## View transitions

```js
if (document.startViewTransition) document.startViewTransition(() => renderProductPage());
else renderProductPage();
```

The browser snapshots the old view, performs the change and moves smoothly to the new one. `view-transition-name` links elements "before" and "after". Check support.

## Scroll-driven animations

`animation-timeline: view()` ties the progress of an animation to the scroll position without handlers in script. Not all browsers support it.

## Best practices

- List the animated properties explicitly.
- Wait for `finished` or `transitionend`, not a timer.
- Durations and curves go into variables.

## Common mistakes

- ❌ `transitionend` does not come if the transition never started or was interrupted.
- ❌ `will-change` on all cards.

## Related materials

- [Rendering](../09-browser-rendering/overview.en.md)

## Sources

- [MDN: @starting-style](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@starting-style)
- [MDN: View Transition API](https://developer.mozilla.org/en-US/docs/Web/API/View_Transition_API)
