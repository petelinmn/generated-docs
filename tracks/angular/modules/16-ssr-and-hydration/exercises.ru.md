---
title: "Упражнения: 16 · SSR и гидратация"
lang: ru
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

# Упражнения: 16 · SSR и гидратация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в Node.js (серверные) или jsdom.

## 1. Заголовок на сервере

**Задача:** задайте `document.title` через сервис `Title` и убедитесь, что он есть в серверном HTML.

**Ожидаемый результат:** `<title>Products</title>`.

<details><summary>Подсказка</summary>

`inject(Title)`.

</details>

<details><summary>Решение</summary>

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

## 2. Дождаться данных

**Задача:** сервер должен отдать значение, полученное асинхронно через 20 мс.

**Ожидаемый результат:** `ready` в HTML.

<details><summary>Подсказка</summary>

`PendingTasks`.

</details>

<details><summary>Решение</summary>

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

## 3. Доступ к хранилищу

**Задача:** сервис темы читает `localStorage` только в браузере.

**Ожидаемый результат:** `dark`.

<details><summary>Подсказка</summary>

`afterNextRender`.

</details>

<details><summary>Решение</summary>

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
