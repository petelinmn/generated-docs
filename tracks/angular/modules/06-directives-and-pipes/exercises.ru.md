---
title: "Упражнения: 06 · Директивы и пайпы"
lang: ru
track: angular
kind: module
doc: exercises
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 06 · Директивы и пайпы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Пайп времени чтения

**Задача:** из числа слов получите `N min`, не меньше 1.

**Ожидаемый результат:** `1 min | 3 min`.

<details><summary>Подсказка</summary>

`Math.max` и `Math.ceil`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, Pipe, PipeTransform } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'readingTime' })
class ReadingTimePipe implements PipeTransform {
  transform(words: number, perMinute = 200): string {
    return `${Math.max(1, Math.ceil(words / perMinute))} min`;
  }
}

@Component({
  selector: 'app-root',
  imports: [ReadingTimePipe],
  template: `{{ 50 | readingTime }} | {{ 450 | readingTime }}`,
})
class App {}

console.log(html(await render(App)));
```

```text
1 min | 3 min
```

</details>

## 2. Директива внешней ссылки

**Задача:** ссылкам добавьте `target="_blank"` и `rel="noopener noreferrer"`.

**Ожидаемый результат:** Ссылка с тремя атрибутами.

<details><summary>Подсказка</summary>

Статические значения в `host`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, Directive } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: 'a[appExternal]',
  host: { target: '_blank', rel: 'noopener noreferrer' },
})
class External {}

@Component({
  selector: 'app-root',
  imports: [External],
  template: `<a appExternal href="https://angular.dev">Docs</a>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<a target="_blank" rel="noopener noreferrer" appexternal="" href="https://angular.dev">Docs</a>
```

</details>

## 3. Своё unless

**Задача:** структурная директива показывает содержимое, когда условие ложно.

**Ожидаемый результат:** Видно `offline`, затем пусто.

<details><summary>Подсказка</summary>

`effect` и `ViewContainerRef`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, Directive, effect, inject, input, signal, TemplateRef, ViewContainerRef } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appUnless]' })
class Unless {
  readonly appUnless = input.required<boolean>();

  constructor() {
    const template = inject(TemplateRef);
    const container = inject(ViewContainerRef);
    effect(() => {
      container.clear();
      if (!this.appUnless()) container.createEmbeddedView(template);
    });
  }
}

@Component({
  selector: 'app-root',
  imports: [Unless],
  template: `<p *appUnless="online()">offline</p>`,
})
class App {
  readonly online = signal(false);
}

const fixture = await render(App);
console.log(html(fixture));
fixture.componentInstance.online.set(true);
await fixture.whenStable();
console.log(`[${html(fixture)}]`);
```

```text
<p>offline</p>
[]
```

</details>
