---
title: "14 · Styling and animations: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Styling and animations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Animations, their limits and pitfalls.

## animate.enter and animate.leave

jsdom has no `Element.getAnimations`, and without it Angular skips animations. For the three examples below the test environment added the stub `Element.prototype.getAnimations = () => []`. A browser needs none.

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-note',
  styles: `
    .fade-in { animation: fade 200ms }
    .fade-out { animation: fade 200ms reverse }
    @keyframes fade { from { opacity: 0 } }
  `,
  template: `@if (open()) { <p animate.enter="fade-in" animate.leave="fade-out">saved</p> }`,
})
class Note {
  readonly open = signal(false);
}

TestBed.configureTestingModule({ animationsEnabled: true }); // off in tests by default
const fixture = TestBed.createComponent(Note);
const dom = () => (fixture.nativeElement as HTMLElement).innerHTML.replace(/<!--.*?-->| _ng[\w-]+=""/g, '');
const wait = () => new Promise((resolve) => setTimeout(resolve, 50));
await fixture.whenStable();

fixture.componentInstance.open.set(true);
await fixture.whenStable();
console.log('entering:', dom());
await wait();
console.log('entered: ', dom());

fixture.componentInstance.open.set(false);
await fixture.whenStable();
console.log('leaving: ', dom());
await wait();
console.log('left:    ', JSON.stringify(dom()));
```

```text
entering: <p class="fade-in">saved</p>
entered:  <p class="">saved</p>
leaving:  <p class="fade-out">saved</p>
left:     ""
```

The element is removed only after the leave animation.

## A custom animation through the event

```ts
import { AnimationCallbackEvent, Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-note', template: `@if (open()) { <p (animate.leave)="leave($event)">bye</p> }` })
class Note {
  readonly open = signal(true);
  finish = () => {};

  protected leave(event: AnimationCallbackEvent): void {
    console.log('leave handler for', event.target.tagName);
    this.finish = () => event.animationComplete(); // call it when your animation ends
  }
}

TestBed.configureTestingModule({ animationsEnabled: true });
const fixture = TestBed.createComponent(Note);
const text = () => JSON.stringify((fixture.nativeElement as HTMLElement).textContent);
const wait = () => new Promise((resolve) => setTimeout(resolve, 50));
await fixture.whenStable();

fixture.componentInstance.open.set(false);
await fixture.whenStable();
console.log('condition is false, element:', text());
fixture.componentInstance.finish();
await wait();
console.log('after animationComplete:', text());
```

```text
leave handler for P
condition is false, element: "bye"
after animationComplete: ""
```

## The safety timeout

```ts
import { AnimationCallbackEvent, Component, MAX_ANIMATION_TIMEOUT, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-note', template: `@if (open()) { <p (animate.leave)="forget($event)">bye</p> }` })
class Note {
  readonly open = signal(true);
  protected forget(_: AnimationCallbackEvent): void {} // animationComplete is never called
}

TestBed.configureTestingModule({
  animationsEnabled: true,
  providers: [{ provide: MAX_ANIMATION_TIMEOUT, useValue: 100 }], // 4000 by default
});
const fixture = TestBed.createComponent(Note);
const text = () => JSON.stringify((fixture.nativeElement as HTMLElement).textContent);
const wait = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));
await fixture.whenStable();

fixture.componentInstance.open.set(false);
await wait(20);
console.log(text());
await wait(300);
console.log(text());
```

```text
"bye"
""
```

## Reference and limits

| Form | Example |
|---|---|
| a static class | `animate.enter="fade-in"` |
| an expression | `[animate.leave]="leaveClass()"` |
| a handler | `(animate.leave)="leave($event)"` |
| in `host` | on the component element itself |

| Limit | Consequence |
|---|---|
| an element with child components is removed | their internal `animate.leave` do not run |
| waiting for child leave animations | only within the same template |
| legacy animations (`@angular/animations`) | deprecated since 20.2; do not mix within one component |
| tests | animations are off unless `animationsEnabled` is set |

> ⚠️ Check: The expression and `host` forms and the child component behaviour come from the documentation; they were not run here.

## Pitfalls

- `::ng-deep` without a preceding `:host` changes the whole page.
- Parent styles do not reach a child component's markup.
- A component element is inline by default: set `:host { display: block }`.
- `[style.color]="null"` erases a static style too.
- An object in `[class]` or `[style]` must be replaced, not mutated.
- Animating `width` and `height` costs more than `transform` and `opacity`.
- Respect the `prefers-reduced-motion` setting.

> ⚠️ Check: The points on layout, performance and `prefers-reduced-motion` are properties of CSS and browsers; they were not checked in jsdom.

## Interview questions

<details><summary>1. Where do component `styles` apply?</summary>

In its template.

→ [basics](basics.en.md#where-styles-go)

</details>

<details><summary>2. How to set a width in pixels from code?</summary>

`[style.width.px]`.

→ [basics](basics.en.md#class-and-style-bindings)

</details>

<details><summary>3. What is `:host`?</summary>

The component's own element.

→ [basics](basics.en.md#the-component-element)

</details>

<details><summary>4. How is scoping done?</summary>

With attributes in markup and selectors.

→ [advanced](advanced.en.md#how-scoping-works)

</details>

<details><summary>5. What does `None` do?</summary>

Styles become global.

→ [advanced](advanced.en.md#encapsulation-modes)

</details>

<details><summary>6. `[style.color]="null"` with a static `color`?</summary>

There is no color.

→ [advanced](advanced.en.md#binding-precedence)

</details>

<details><summary>7. Which wins: `host` or a static style in the parent template?</summary>

The parent template.

→ [advanced](advanced.en.md#a-host-binding-against-the-template)

</details>

<details><summary>8. When is an element with `animate.leave` removed?</summary>

After the animation.

→ [expert](expert.en.md#animateenter-and-animateleave)

</details>

<details><summary>9. What is mandatory in a leave handler?</summary>

Calling `animationComplete`.

→ [expert](expert.en.md#a-custom-animation-through-the-event)

</details>

<details><summary>10. The default timeout?</summary>

4 seconds.

→ [expert](expert.en.md#the-safety-timeout)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

## Sources

- [Component styling](https://angular.dev/guide/components/styling)
- [Class and style bindings](https://angular.dev/guide/templates/binding)
- [Enter and leave animations](https://angular.dev/guide/animations)
- [prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion)
