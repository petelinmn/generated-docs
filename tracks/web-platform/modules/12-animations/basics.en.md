---
title: "Animations and transitions: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Animations and transitions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-css-cascade-and-selectors/overview.en.md), [module 09](../09-browser-rendering/overview.en.md) · **Time:** ~2 h

## What this module is about

A buyer presses "Add to cart" and the counter in the corner changes silently — many do not notice and press again. A short movement explains what happened. But movement done through width and margins stutters, and some people feel unwell from it.

By the end you can add a transition and an animation, choose cheap properties, wait for an animation to end and respect the motion setting.

## The model

A transition is a lift: name the floor and it rides smoothly from the current one. An animation is a dance from notes: the steps are written in advance and do not depend on what was before.

```mermaid
flowchart LR
  A["state A"] -->|property changes| T["transition: interpolate A to B"]
  T --> B["state B"]
  K["@keyframes: 0% ... 100%"] --> AN["animation: plays the script"]
```

## Key concepts

**Interpolation** is computing the intermediate values between the start and the end: halfway from 100 to 300 pixels the width is 200. Without it a style change is instant and the eye does not see what moved from where. Numbers, lengths and colours can be interpolated; between words such as `block` and `none` there is no intermediate value.

**A frame** is one update of the picture on the screen. At 60 Hz a frame lasts about 16 ms, and everything the browser does for an animation must fit into it. If it does not, the frame is skipped and the movement looks jerky.

**A keyframe** is a state set at a certain point of an animation: `from`, `to` or percentages. Only the reference points are described, the browser computes the rest. There may be any number of points: for example, enlarge a badge in the middle and bring it back by the end.

**The compositor** is the part of the browser that puts finished layers together into the picture. It can shift, rotate or fade an already painted layer without layout or paint, so `transform` and `opacity` are cheap even when the page is busy.

**The "reduce motion" setting** is switched on in the operating system by people for whom large movements on screen cause dizziness or nausea, and by those who simply find them distracting. A site learns about it through the `prefers-reduced-motion` media query. The point is not to remove all feedback: a colour change and a soft appearance are usually kept.

## A transition

```css
.cart-badge { transition: transform 200ms ease-out; }
.cart-badge.bump { transform: scale(1.4); }
```

Four parts: property, duration, timing function, delay. The timing function sets the pace: `linear` is uniform, `ease-out` fast at the start and soft at the end (good for a response to an action), `steps(5)` jumps.

## A keyframe animation

```css
@keyframes pulse { from { opacity: 1; } to { opacity: 0.2; } }
.dot.on { animation: pulse 100ms linear 2 alternate; }
```

`2` is the number of iterations (`infinite` for endless), `alternate` goes there and back, `animation-fill-mode: forwards` keeps the last frame.

## What a script sees

```html
<!doctype html>
<meta charset="utf-8">
<style>
  #box { width: 100px; transition: width 200ms linear, opacity 200ms; }
  #box.wide { width: 300px; }
  @keyframes pulse { from { opacity: 1; } to { opacity: 0.2; } }
  #dot.on { animation: pulse 100ms linear 2 alternate; }
</style>
<div id="box">box</div><div id="dot">dot</div>
<script>
const box = document.querySelector('#box'), dot = document.querySelector('#dot');
const w = () => Math.round(parseFloat(getComputedStyle(box).width));
for (const t of ['transitionrun', 'transitionend']) box.addEventListener(t, e => console.log(`${t} ${e.propertyName} width=${w()}`));
for (const t of ['animationstart', 'animationiteration', 'animationend']) dot.addEventListener(t, () => console.log(t));
box.offsetWidth; // the starting style must be computed first
box.classList.add('wide');
const [a] = box.getAnimations();
console.log(`animations=${box.getAnimations().length} ${a.constructor.name} state=${a.playState} width=${w()}`);
a.pause(); a.currentTime = 100;
console.log(`at 100ms: width=${w()}`);
a.play();
a.finished.then(() => { console.log('finished promise'); dot.classList.add('on'); });
</script>
```

```text
animations=1 CSSTransition state=running width=100
at 100ms: width=200
transitionrun width width=200
finished promise
transitionend width width=300
animationstart
animationiteration
animationend
```

Reading it:

- Right after adding the class the width is still 100: the transition has just begun.
- A transition is an animation object: it can be paused and rewound. At the middle (100 of 200 ms) the width is 200.
- Events arrive asynchronously, apart from the line of code that caused them.
- `opacity` is declared in `transition` but did not change — there is no transition.
- Two iterations give one `animationiteration` event.
- The `box.offsetWidth` line is required: without it the element has no computed starting style yet, no transition appears and `a` stays `undefined`.

## What to animate

The same visible effect can come from a shift or from a width change. The layout counter over a one-second transition:

```text
transform transition: layouts=1
width transition: layouts on every frame (more than 10)
```

`transform` and `opacity` need no [layout](../09-browser-rendering/basics.en.md) and are done by the compositor. `width`, `height`, `top`, `margin` recalculate layout on every frame.

## Less motion

```css
@media (prefers-reduced-motion: reduce) {
  .cart-badge { transition: none; }
}
```

Large movements and scaling are replaced by a fade or removed.

## When to use what

| Task | Fits |
|---|---|
| a hover response, opening a panel | `transition` |
| a loading spinner, repeating motion | `@keyframes` |
| control from script, computed values | `element.animate()` |
| changing the page view | View Transitions |
| physics, a game, drawing | `requestAnimationFrame` and canvas |

A response to an action usually takes 100–300 ms: longer feels slow.

## Try it yourself

<details>
<summary>Delete the <code>box.offsetWidth</code> line.</summary>

The width becomes 300 at once, without a transition, and `a.constructor` throws an error.

</details>

<details>
<summary>Replace <code>linear</code> with <code>ease-out</code> and look at the width at 100 ms.</summary>

It is more than 200: most of the way is covered at the start.

</details>

<details>
<summary>Add <code>animation-fill-mode: forwards</code>.</summary>

With an even number of iterations and `alternate` the last frame equals `from`, the dot stays opaque.

</details>

## Beginner mistakes

- ❌ `transition: all` — unintended things animate too.
- ❌ Movement through `left` and `width`.
- ❌ Waiting for the end with `setTimeout` and a duration duplicated in script.
- ❌ Forgetting `prefers-reduced-motion`.

## Summary

- A transition reacts to a change, an animation plays a script.
- `transform` and `opacity` are the cheapest.
- `getAnimations()` and `finished` give control.
- Motion is subject to the user's wish.

**Next:** there are many styles now and they get in each other's way — [module 13](../13-css-architecture/overview.en.md). View transitions are in [advanced theory](advanced.en.md).

## Related materials

- [Accessibility](../08-accessibility/overview.en.md)

## Sources

- [MDN: Using CSS transitions](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Transitions/Using)
- [MDN: Web Animations API](https://developer.mozilla.org/en-US/docs/Web/API/Web_Animations_API)
- [web.dev: Animations guide](https://web.dev/articles/animations-guide)
