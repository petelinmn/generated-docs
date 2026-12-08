---
title: "Exercises: 16 · SSR and hydration"
lang: en
track: angular
kind: module
doc: exercises
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# Exercises: 16 · SSR and hydration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in Node.js (server) or jsdom.

## 1. A title on the server

**Task:** set the page title via the `Title` service and check it is in the server HTML.

**Expected result:** `<title>Products</title>`.

<details><summary>Hint</summary>

`inject(Title)`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, inject } from '@angular/core';
import { bootstrapApplication, BootstrapContext, Title } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-root', template: `` })
class App {
  constructor() {
    inject(Title).setTitle('Products');
  }
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering()] }, context);
const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
console.log(page.match(/<title>.*<\/title>/)![0]);
```

```text
Angular is running in development mode.
<title>Products</title>
```

</details>

## 2. Wait for data

**Task:** the server must send a value obtained asynchronously after 20 ms.

**Expected result:** `ready` in the HTML.

<details><summary>Hint</summary>

`PendingTasks`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, inject, PendingTasks, signal } from '@angular/core';
import { bootstrapApplication, BootstrapContext } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-root', template: `{{ value() }}` })
class App {
  protected readonly value = signal('loading');
  constructor() {
    inject(PendingTasks).run(async () => {
      await new Promise((resolve) => setTimeout(resolve, 20));
      this.value.set('ready');
    });
  }
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering()] }, context);
const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
console.log(page.match(/<app-root[^>]*>(.*?)<\/app-root>/)![1]);
```

```text
Angular is running in development mode.
ready
```

</details>

## 3. Storage access

**Task:** a theme service reads `localStorage` only in the browser.

**Expected result:** `dark`.

<details><summary>Hint</summary>

`afterNextRender`.

</details>

<details><summary>Solution</summary>

```ts
import { afterNextRender, Component, signal } from '@angular/core';
import { render, html } from './harness';

localStorage.setItem('theme', 'dark');

@Component({ selector: 'app-theme', template: `{{ theme() }}` })
class Theme {
  protected readonly theme = signal('light'); // the value the server renders
  constructor() {
    afterNextRender(() => this.theme.set(localStorage.getItem('theme') ?? 'light'));
  }
}

const fixture = await render(Theme);
await fixture.whenStable();
console.log(html(fixture));
```

```text
dark
```

</details>
