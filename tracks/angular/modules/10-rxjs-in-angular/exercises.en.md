---
title: "Exercises: 10 · RxJS in Angular"
lang: en
track: angular
kind: module
doc: exercises
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-07
---

# Exercises: 10 · RxJS in Angular

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A clock from a stream

**Task:** turn a value stream into a signal with an initial value.

**Expected result:** `0`, then `3`.

<details><summary>Hint</summary>

`toSignal` with `initialValue`.

</details>

<details><summary>Solution</summary>

```ts
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';

const ticks$ = new Subject<number>();
const tick = TestBed.runInInjectionContext(() => toSignal(ticks$, { initialValue: 0 }));

console.log(tick());
[1, 2, 3].forEach((n) => ticks$.next(n));
console.log(tick());
```

```text
0
3
```

</details>

## 2. A service subscription

**Task:** a component-level service listens and unsubscribes with the component.

**Expected result:** `got a`, `observed: false`.

<details><summary>Hint</summary>

`takeUntilDestroyed` in the service constructor.

</details>

<details><summary>Solution</summary>

```ts
import { Component, inject, Service } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';

const bus$ = new Subject<string>();

@Service({ autoProvided: false })
class Listener {
  constructor() {
    bus$.pipe(takeUntilDestroyed()).subscribe((v) => console.log('got', v));
  }
}

@Component({ selector: 'app-panel', template: ``, providers: [Listener] })
class Panel {
  protected readonly listener = inject(Listener);
}

const fixture = TestBed.createComponent(Panel);
bus$.next('a');
fixture.destroy();
bus$.next('b');
console.log('observed:', bus$.observed);
```

```text
got a
observed: false
```

</details>

## 3. Reloading

**Task:** a resource counting loads, with `reload`.

**Expected result:** `load 1`, then `load 2`.

<details><summary>Hint</summary>

`resource` and `whenStable`.

</details>

<details><summary>Solution</summary>

```ts
import { ApplicationRef, resource } from '@angular/core';
import { TestBed } from '@angular/core/testing';

let loads = 0;
const data = TestBed.runInInjectionContext(() => resource({ loader: async () => `load ${++loads}` }));
const settle = () => TestBed.inject(ApplicationRef).whenStable();

TestBed.tick();
await settle();
console.log(data.value());
data.reload();
TestBed.tick();
await settle();
console.log(data.value());
```

```text
load 1
load 2
```

</details>
