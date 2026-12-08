---
title: "03 · Сигналы: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Сигналы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Чтение после await

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const id = signal(1);
const lang = signal('en');
let runs = 0;

TestBed.runInInjectionContext(() => {
  effect(async () => {
    runs += 1;
    const current = id(); // tracked
    await Promise.resolve();
    console.log('load', current, lang()); // lang is read too late
  });
});

const settle = async () => {
  TestBed.tick();
  await new Promise((resolve) => setTimeout(resolve));
};

await settle();
lang.set('ru');
await settle();
console.log('runs:', runs);
```

```text
load 1 en
runs: 1
```

Отслеживается только синхронная часть. Прочитайте все нужные сигналы до первого `await`; для асинхронной загрузки есть `resource` (модуль 10).

## Запись из computed

```ts
import { computed, signal } from '@angular/core';

const count = signal(0);
const other = signal(0);
const broken = computed(() => {
  other.set(1); // a computation must not write
  return count();
});

try {
  broken();
} catch (e) {
  console.log((e as Error).message.split(':')[0]);
}
```

```text
NG0600
```

## Запись из effect

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const source = signal(1);
const copy = signal(0);

TestBed.runInInjectionContext(() => {
  effect(() => copy.set(source() * 10)); // allowed, but computed is the right tool
});

console.log(copy());
TestBed.tick();
console.log(copy()); // stale until the effect has run
```

```text
0
10
```

Копирование состояния эффектом даёт лишний шаг и промежуточное устаревшее значение. Берите `computed` или `linkedSignal`.

## Своё равенство

```ts
import { computed, signal } from '@angular/core';

type Point = { x: number; y: number };
const point = signal<Point>({ x: 1, y: 2 }, { equal: (a, b) => a.x === b.x && a.y === b.y });
const text = computed(() => {
  console.log('computing');
  return `${point().x}:${point().y}`;
});

console.log(text());
point.set({ x: 1, y: 2 }); // equal: ignored
console.log(text());
```

```text
computing
1:2
1:2
```

## Только для чтения

```ts
import { signal } from '@angular/core';

class Store {
  readonly #items = signal<string[]>([]);
  readonly items = this.#items.asReadonly();
}

new Store().items.set(['x']);
```

```text
main.ts:8:19 - error TS2339: Property 'set' does not exist on type 'Signal<string[]>'.

8 new Store().items.set(['x']);
                    ~~~
```

```ts
import { computed, signal } from '@angular/core';

class Store {
  readonly #items = signal<readonly string[]>([]);
  readonly items = this.#items.asReadonly();
  readonly count = computed(() => this.#items().length);

  add(item: string): void {
    this.#items.update((items) => [...items, item]);
  }
}

const store = new Store();
store.add('tea');
console.log(store.items(), store.count());
```

```text
[ 'tea' ] 1
```

`asReadonly` убирает `set` и `update`, но не защищает объект внутри от мутации — поэтому в типе `readonly`-массив.

## Проверка типа

```ts
import { computed, isSignal, signal } from '@angular/core';

const a = signal(1);
console.log(isSignal(a), isSignal(computed(() => a())), isSignal(() => 1));
```

```text
true true false
```

## Справочник

| API | Назначение |
|---|---|
| `signal(v, { equal })` | записываемый сигнал |
| `.set`, `.update`, `.asReadonly` | запись и доступ для чтения |
| `computed(fn, { equal })` | производное только для чтения |
| `linkedSignal(fn)` | записываемое производное |
| `linkedSignal({ source, computation })` | то же с доступом к прошлому значению |
| `effect(fn, { injector, manualCleanup })` | побочный эффект |
| `afterRenderEffect` | эффект после обновления DOM, только на клиенте |
| `untracked(fn)` | чтение без зависимости |
| `isSignal(x)` | проверка |

Реактивный контекст — это вычисление `computed` и `linkedSignal`, эффекты, отрисовка шаблона и функция `params` у `resource`. `afterRenderEffect` принимает объект с фазами `earlyRead`, `write`, `mixedReadWrite`, `read`.

> ⚠️ Проверить: 

## Подвохи

- Забытые скобки: `if (this.busy)` всегда истинно.
- `push` в массив внутри сигнала не обновит ни `computed`, ни шаблон.
- Эффект не выполняется синхронно: сразу после `set` побочного действия ещё нет.
- Промежуточные значения эффект может не увидеть.
- Эффект, пишущий в свою же зависимость без условия остановки, зацикливается.
- `computed` с побочными эффектами выполнится не тогда и не столько раз, как ожидается.
- Сигнал, прочитанный только в одной ветке, не отслеживается, пока ветка не выполнялась.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Как прочитать сигнал?</summary>

Вызвать его.

→ [основы](basics.ru.md#signal-и-computed)

</details>

<details><summary>2. Когда вычисляется `computed`?</summary>

При первом чтении и после изменения зависимостей — тоже при чтении.

→ [основы](basics.ru.md#лень-и-кэш)

</details>

<details><summary>3. Почему `push` не обновил?</summary>

Ссылка не изменилась.

→ [основы](basics.ru.md#меняйте-значение-а-не-объект)

</details>

<details><summary>4. Выполняется ли эффект синхронно с `set`?</summary>

Нет.

→ [основы](basics.ru.md#effect)

</details>

<details><summary>5. Какие сигналы отслеживаются?</summary>

Прочитанные в последнем запуске.

→ [продвинутая](advanced.ru.md#динамические-зависимости)

</details>

<details><summary>6. Когда вызывается `onCleanup`?</summary>

Перед следующим запуском и при уничтожении.

→ [продвинутая](advanced.ru.md#очистка-и-уничтожение)

</details>

<details><summary>7. Что делает `untracked`?</summary>

Читает без подписки.

→ [продвинутая](advanced.ru.md#untracked)

</details>

<details><summary>8. Чем `linkedSignal` отличается от `computed`?</summary>

В него можно писать.

→ [продвинутая](advanced.ru.md#linkedsignal)

</details>

<details><summary>9. Отслеживается ли чтение после `await`?</summary>

Нет.

→ [эксперт](expert.ru.md#чтение-после-await)

</details>

<details><summary>10. Можно ли писать сигнал в `computed`?</summary>

Нет, ошибка NG0600.

→ [эксперт](expert.ru.md#запись-из-computed)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [RxJS: Subject и разделение потока](../../../rxjs/modules/07-subjects-and-sharing/overview.ru.md)
- [Состояние и события в React](../../../react/modules/03-state-and-events/overview.ru.md)

## Источники

- [Signals](https://angular.dev/guide/signals)
- [linkedSignal](https://angular.dev/guide/signals/linked-signal)
- [Effects](https://angular.dev/guide/signals/effect)
- [effect API](https://angular.dev/api/core/effect)
