---
title: "Упражнения: 15 · Производительность"
lang: ru
track: angular
kind: module
doc: exercises
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# Упражнения: 15 · Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Сортировка без лишней работы

**Задача:** отсортированный список через `computed`, исходный массив не меняется.

**Ожидаемый результат:** `1,2,3` и `3,1,2`.

<details><summary>Подсказка</summary>

`toSorted`.

</details>

<details><summary>Решение</summary>

```ts
import { computed, signal } from '@angular/core';

const numbers = signal([3, 1, 2]);
const sorted = computed(() => numbers().toSorted((a, b) => a - b));

console.log(sorted().join());
console.log(numbers().join());
```

```text
1,2,3
3,1,2
```

</details>

## 2. Отложенный блок по таймеру

**Задача:** покажите содержимое через 30 мс, до этого — заглушку.

**Ожидаемый результат:** `wait`, затем `ready`.

<details><summary>Подсказка</summary>

`on timer(30ms)`.

</details>

<details><summary>Решение</summary>

```ts
import { Component } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-page',
  template: `@defer (on timer(30ms)) { ready } @placeholder { <p>wait</p> }`,
})
class Page {}

const fixture = await render(Page);
const text = () => (fixture.nativeElement as HTMLElement).textContent!.trim();
console.log(text());
await new Promise((resolve) => setTimeout(resolve, 100));
console.log(text());
```

```text
wait
ready
```

</details>

## 3. Свой стратег предзагрузки

**Задача:** загружайте заранее только маршруты с `data.preload`.

**Ожидаемый результат:** загружен только `a`.

<details><summary>Подсказка</summary>

Интерфейс `PreloadingStrategy`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { PreloadingStrategy, provideRouter, Route, Router, RouterPreloader, withPreloading } from '@angular/router';
import { Observable, of } from 'rxjs';

@Service()
class Selective implements PreloadingStrategy {
  preload(route: Route, load: () => Observable<unknown>): Observable<unknown> {
    return route.data?.['preload'] ? load() : of(null);
  }
}

@Component({ template: `` })
class Page {}

const loaded: string[] = [];
const lazy = (path: string, preload: boolean): Route => ({
  path,
  data: { preload },
  loadComponent: async () => (loaded.push(path), Page),
});

TestBed.configureTestingModule({
  providers: [
    provideRouter([{ path: '', component: Page }, lazy('a', true), lazy('b', false)], withPreloading(Selective)),
  ],
});
TestBed.inject(RouterPreloader).setUpPreloading(); // done by bootstrapApplication in an app
TestBed.inject(Router).initialNavigation();
await new Promise((resolve) => setTimeout(resolve, 50));
console.log(loaded.join());
```

```text
a
```

</details>
