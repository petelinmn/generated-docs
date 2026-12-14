---
title: "03 · Сигналы: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Сигналы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Значения, производные значения и эффекты.

## signal и computed

```ts
import { computed, signal } from '@angular/core';

const price = signal(10);
const quantity = signal(2);
const total = computed(() => price() * quantity());

console.log(total());
quantity.set(5);
price.update((value) => value + 1);
console.log(total());
```

```text
20
55
```

`set` задаёт значение, `update` вычисляет новое из старого.

## Лень и кэш

```ts
import { computed, signal } from '@angular/core';

const count = signal(1);
const double = computed(() => {
  console.log('computing');
  return count() * 2;
});

console.log('declared');
console.log(double());
console.log(double()); // cached
count.set(2);
count.set(3);
console.log('changed twice');
console.log(double()); // computed once
```

```text
declared
computing
2
2
changed twice
computing
6
```

## Сигналы в компоненте

```ts
import { Component, computed, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-cart',
  template: `<p>{{ items().length }} items, {{ total() }} EUR</p>`,
})
class Cart {
  readonly items = signal<number[]>([]);
  protected readonly total = computed(() => this.items().reduce((sum, price) => sum + price, 0));
}

const fixture = await render(Cart);
console.log(html(fixture));

fixture.componentInstance.items.set([3, 4]);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<p>0 items, 0 EUR</p>
<p>2 items, 7 EUR</p>
```

Шаблон прочитал `items` и `total`, поэтому изменение сигнала само запланировало обновление.

## Меняйте значение, а не объект

```ts
import { computed, signal } from '@angular/core';

const tags = signal(['a']);
const size = computed(() => {
  console.log('computing');
  return tags().length;
});

console.log(size());
tags().push('b'); // mutation: nobody is notified
console.log(size());
tags.update((list) => [...list, 'c']); // a new array
console.log(size());
```

```text
computing
1
1
computing
3
```

По умолчанию значения сравниваются по ссылке (`Object.is`): тот же массив считается тем же значением.

## effect

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const theme = signal('light');

TestBed.runInInjectionContext(() => {
  effect(() => console.log('effect sees', theme()));
});

console.log('declared');
TestBed.tick(); // runs pending effects, as change detection would

theme.set('blue');
theme.set('dark');
console.log('changed twice');
TestBed.tick();
```

```text
declared
effect sees light
changed twice
effect sees dark
```

Эффект выполняется не в момент изменения, а позже, вместе с обнаружением изменений, и видит последнее значение: `blue` он не увидел.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [RxJS: Subject и разделение потока](../../../rxjs/modules/07-subjects-and-sharing/overview.ru.md)
- [Состояние и события в React](../../../react/modules/03-state-and-events/overview.ru.md)

## Источники

- [Signals](https://angular.dev/guide/signals)
- [linkedSignal](https://angular.dev/guide/signals/linked-signal)
- [Effects](https://angular.dev/guide/signals/effect)
- [effect API](https://angular.dev/api/core/effect)
