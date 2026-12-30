---
title: "Animations and transitions: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Animations and transitions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Place in the cascade

Animation values beat normal declarations but lose to `!important`. Transitions beat everything, including `!important`: while a transition runs, the intermediate value applies.

## Interpolation

Numbers, lengths and colours interpolate; `display`, `font-family` switch at once. `height: auto` does not interpolate without `interpolate-size: allow-keywords`; the `grid-template-rows: 0fr → 1fr` trick works more widely.

## The compositor

`transform` and `opacity` can run off the main thread and do not freeze during a long task. An animation driven by `requestAnimationFrame` does.

## Reference

| Property | Values |
|---|---|
| `transition-behavior` | `normal`, `allow-discrete` |
| `animation-direction` | `normal`, `reverse`, `alternate`, `alternate-reverse` |
| `animation-fill-mode` | `none`, `forwards`, `backwards`, `both` |
| `animation-play-state` | `running`, `paused` |
| `animation-composition` | `replace`, `add`, `accumulate` |

| `Animation` object | Purpose |
|---|---|
| `play/pause/reverse/cancel/finish` | control |
| `currentTime`, `playbackRate` | time and speed |
| `finished`, `ready` | promises |

## Gotchas

- `finished` is rejected on `cancel()`.
- Animations in a background tab do not advance `requestAnimationFrame`.
- `transform` does nothing on an inline element.
- Restarting the same CSS animation needs removing the class and forcing a style recalculation — or use `animate()`.
- Flashing more than three times a second is dangerous.

## Trade-offs and alternatives

CSS is simpler and declarative; WAAPI gives control; libraries add physics and orchestration at the price of weight. Video and Lottie suit complex graphics.

## Code review

Bad:

```css
.panel { transition: all 1s; left: -300px; }
.panel.open { left: 0; }
```

```js
panel.classList.add('open');
setTimeout(() => panel.querySelector('input').focus(), 1000);
```

Comments: `all`; animating `left`; a second is too long; the focus delay is a hard-coded number; the motion setting is ignored.

Better:

```css
.panel { transform: translateX(-100%); transition: transform 200ms ease-out; }
.panel.open { transform: none; }
@media (prefers-reduced-motion: reduce) { .panel { transition: none; } }
```

```js
panel.classList.add('open');
Promise.allSettled(panel.getAnimations().map(a => a.finished)).then(() => panel.querySelector('input').focus());
```

## Code review checklist

- Are `transform`/`opacity` animated?
- Are properties listed?
- How does the code learn about the end?
- Is `reduced-motion` respected?
- Does the animation not block user actions?

## Interview questions

**1. `transition` versus `animation`?**

<details><summary>Answer</summary>

A reaction to a change versus frames described in advance.

</details>

**2. Which properties are cheap?**

<details><summary>Answer</summary>

`transform`, `opacity`.

</details>

**3. Why does a transition not start for a new element?**

<details><summary>Answer</summary>

There is no computed starting state.

</details>

**4. How to wait for the end?**

<details><summary>Answer</summary>

`animation.finished` or an event.

</details>

**5. What does `fill-mode: forwards` do?**

<details><summary>Answer</summary>

Keeps the final frame.

</details>

**6. Which is stronger: an animation or `!important`?**

<details><summary>Answer</summary>

`!important`.

</details>

**7. Why is `height: auto` hard to animate?**

<details><summary>Answer</summary>

The keyword does not interpolate.

</details>

**8. Why `allow-discrete`?**

<details><summary>Answer</summary>

Transitions for discrete properties such as `display`.

</details>

**9. What are View Transitions?**

<details><summary>Answer</summary>

A smooth change of DOM states from snapshots.

</details>

**10. How to respect the motion setting?**

<details><summary>Answer</summary>

`prefers-reduced-motion`.

</details>

**11. What happens to a CSS animation while the thread is busy?**

<details><summary>Answer</summary>

`transform`/`opacity` usually continue on the compositor.

</details>

## Cheat sheet

- A response: `transition: transform 150ms ease-out`.
- The end: `animation.finished`.

## Related materials

- [Core Web Vitals](../14-web-vitals/overview.en.md)

## Sources

- [CSS Transitions](https://www.w3.org/TR/css-transitions-1/)
- [Web Animations](https://www.w3.org/TR/web-animations-1/)
