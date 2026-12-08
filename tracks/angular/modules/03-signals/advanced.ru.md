---
title: "03 · Сигналы: продвинутая теория"
lang: ru
track: angular
kind: module
doc: advanced
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Сигналы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Динамические зависимости

```ts
import { computed, signal } from '@angular/core';

const showName = signal(false);
const name = signal('Ann');
const label = computed(() => {
  console.log('computing');
  return showName() ? name() : 'hidden';
});

console.log(label());
name.set('Bob'); // not a dependency yet
console.log(label());
showName.set(true);
console.log(label());
name.set('Dan'); // a dependency now
console.log(label());
```

```text
computing
hidden
hidden
computing
Bob
computing
Dan
```

## Очистка и уничтожение

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const room = signal('general');

const ref = TestBed.runInInjectionContext(() =>
  effect((onCleanup) => {
    const name = room();
    console.log('join', name);
    onCleanup(() => console.log('leave', name));
  }),
);

TestBed.tick();
room.set('random');
TestBed.tick();
ref.destroy();
```

```text
join general
leave general
join random
leave random
```

## Контекст внедрения

```ts
import { effect } from '@angular/core';

try {
  effect(() => {});
} catch (e) {
  console.log((e as Error).message.split('.')[0]);
}
```

```text
NG0203: effect() can only be used within an injection context such as a constructor, a factory function, a field initializer, or a function used with `runInInjectionContext`
```

`effect` вызывают в конструкторе, инициализаторе поля или с параметром `injector`. Эффект компонента уничтожается вместе с компонентом.

## untracked

```ts
import { effect, signal, untracked } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const query = signal('tea');
const user = signal('ann');

TestBed.runInInjectionContext(() => {
  effect(() => {
    const q = query(); // tracked
    console.log('search', q, 'by', untracked(user));
  });
});

TestBed.tick();
user.set('bob');
TestBed.tick(); // nothing: user is not a dependency
query.set('jam');
TestBed.tick();
```

```text
search tea by ann
search jam by bob
```

## linkedSignal

```ts
import { linkedSignal, signal } from '@angular/core';

const options = signal(['ground', 'air']);
const selected = linkedSignal(() => options()[0]!);

console.log(selected());
selected.set('air'); // the user chooses
console.log(selected());
options.set(['sea', 'air']); // the source changes: reset
console.log(selected());
```

```text
ground
air
sea
```

Это записываемый сигнал, который пересчитывается при изменении источника.

## Сохранение выбора

```ts
import { linkedSignal, signal } from '@angular/core';

const options = signal(['ground', 'air']);

// Keep the choice if it is still available.
const selected = linkedSignal<string[], string>({
  source: options,
  computation: (list, previous) => (previous && list.includes(previous.value) ? previous.value : list[0]!),
});

console.log(selected());
selected.set('air');
options.set(['sea', 'air']);
console.log(selected());
options.set(['rail']);
console.log(selected());
```

```text
ground
air
rail
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [RxJS: Subject и разделение потока](../../../rxjs/modules/07-subjects-and-sharing/overview.ru.md)
- [Состояние и события в React](../../../react/modules/03-state-and-events/overview.ru.md)

## Источники

- [Signals](https://angular.dev/guide/signals)
- [linkedSignal](https://angular.dev/guide/signals/linked-signal)
- [Effects](https://angular.dev/guide/signals/effect)
- [effect API](https://angular.dev/api/core/effect)
