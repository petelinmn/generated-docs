---
title: "Упражнения: 10 · RxJS в Angular"
lang: ru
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

# Упражнения: 10 · RxJS в Angular

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Часы из потока

**Задача:** превратите поток значений в сигнал с начальным значением.

**Ожидаемый результат:** `0`, затем `3`.

<details><summary>Подсказка</summary>

`toSignal` с `initialValue`.

</details>

<details><summary>Решение</summary>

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

## 2. Подписка сервиса

**Задача:** сервис компонента слушает поток и отписывается вместе с компонентом.

**Ожидаемый результат:** `got a`, `observed: false`.

<details><summary>Подсказка</summary>

`takeUntilDestroyed` в конструкторе сервиса.

</details>

<details><summary>Решение</summary>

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

## 3. Повторная загрузка

**Задача:** ресурс со счётчиком загрузок и `reload`.

**Ожидаемый результат:** `load 1`, затем `load 2`.

<details><summary>Подсказка</summary>

`resource` и `whenStable`.

</details>

<details><summary>Решение</summary>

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
