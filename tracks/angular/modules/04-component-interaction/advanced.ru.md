---
title: "04 · Взаимодействие компонентов: продвинутая теория"
lang: ru
track: angular
kind: module
doc: advanced
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Взаимодействие компонентов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Преобразование входов

```ts
import { booleanAttribute, Component, input, numberAttribute } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-field',
  template: `{{ size() + 1 }} {{ disabled() }} [{{ name() }}]`,
})
class Field {
  readonly size = input(0, { transform: numberAttribute });
  readonly disabled = input(false, { transform: booleanAttribute });
  readonly name = input('', { transform: (v: string) => v.trim(), alias: 'fieldName' });
}

@Component({
  selector: 'app-root',
  imports: [Field],
  template: `<app-field size="41" disabled fieldName="  email " />`,
})
class App {}

console.log(html(await render(App)).replace(/<app-field[^>]*>/, '<app-field>'));
```

```text
<app-field>42 true [email]</app-field>
```

`transform` меняет принимаемое значение, `alias` — имя в шаблоне.

## model

```ts
import { Component, model, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-rating',
  template: `<button (click)="stars.set(stars() + 1)">{{ stars() }} stars</button>`,
})
class Rating {
  readonly stars = model(0);
}

@Component({
  selector: 'app-root',
  imports: [Rating],
  template: `<app-rating [(stars)]="value" (starsChange)="log($event)" /> parent: {{ value() }}`,
})
class App {
  readonly value = signal(3);
  protected log(v: number): void {
    console.log('starsChange', v);
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));

fixture.componentInstance.value.set(10); // parent to child
await fixture.whenStable();
console.log(html(fixture));
```

```text
starsChange 4
<app-rating><button>4 stars</button></app-rating> parent: 4
<app-rating><button>10 stars</button></app-rating> parent: 10
```

`model` создаёт и выход `starsChange`, поэтому работает `[(stars)]`.

## Запросы к своему шаблону

```ts
import { Component, ElementRef, signal, viewChild, viewChildren } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <input #search />
    @for (item of items(); track item) {
      <p #row>{{ item }}</p>
    }
  `,
})
class App {
  readonly items = signal(['a', 'b']);
  readonly search = viewChild.required<ElementRef<HTMLInputElement>>('search');
  readonly rows = viewChildren<ElementRef<HTMLElement>>('row');
}

const fixture = await render(App);
const app = fixture.componentInstance;
console.log(app.search().nativeElement.tagName, app.rows().length);

app.items.set(['a', 'b', 'c']);
await fixture.whenStable();
console.log(app.rows().map((r) => r.nativeElement.textContent).join());
```

```text
INPUT 2
a,b,c
```

## Запросы к спроецированному

```ts
import { Component, computed, contentChildren, input } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-tab', template: `` })
class Tab {
  readonly title = input.required<string>();
}

@Component({
  selector: 'app-tabs',
  template: `<p>direct: {{ direct() }}</p><p>all: {{ all() }}</p>`,
})
class Tabs {
  private readonly directTabs = contentChildren(Tab);
  private readonly allTabs = contentChildren(Tab, { descendants: true });
  protected readonly direct = computed(() => this.directTabs().map((t) => t.title()).join());
  protected readonly all = computed(() => this.allTabs().map((t) => t.title()).join());
}

@Component({
  selector: 'app-root',
  imports: [Tabs, Tab],
  template: `<app-tabs><app-tab title="one" /><div><app-tab title="two" /></div></app-tabs>`,
})
class App {}

console.log(html(await render(App)).replace(/<app-tab[^>]*><\/app-tab>|<div><\/div>/g, ''));
```

```text
<app-tabs><p>direct: one</p><p>all: one,two</p></app-tabs>
```

`contentChildren` по умолчанию ищет только прямых потомков.

## Входы ещё не готовы в конструкторе

Прямое чтение обязательного входа в конструкторе не компилируется:

```ts
import { Component, input } from '@angular/core';

@Component({ selector: 'app-child', template: `` })
export class Child {
  readonly id = input.required<number>();

  constructor() {
    console.log(this.id());
  }
}
```

```text
main.ts:8:17 - error NG8118: `id` is a required `input` and does not have a value in this context.

8     console.log(this.id());
                  ~~~~~~~
```

Через метод проверка не видит, и ошибка случается во время выполнения:

```ts
import { Component, input } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-child', template: `` })
class Child {
  readonly id = input.required<number>();

  constructor() {
    try {
      this.load(); // the compiler cannot see through a method call
    } catch (e) {
      console.log('constructor:', (e as Error).message.split(':')[0]);
    }
  }
  ngOnInit(): void {
    this.load();
  }
  private load(): void {
    console.log('load', this.id());
  }
}

@Component({ selector: 'app-root', imports: [Child], template: `<app-child [id]="7" />` })
class App {}

await render(App);
```

```text
constructor: NG0950
load 7
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [Пропсы и композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)

## Источники

- [Inputs](https://angular.dev/guide/components/inputs)
- [Outputs](https://angular.dev/guide/components/outputs)
- [Content projection](https://angular.dev/guide/components/content-projection)
- [Queries](https://angular.dev/guide/components/queries)
- [Lifecycle](https://angular.dev/guide/components/lifecycle)
