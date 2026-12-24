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
updated: 2026-12-24
---

# 03 · Сигналы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 02](../02-templates/basics.ru.md) состояние хранилось в сигналах, и шаблон его читал. Здесь сигналы разобраны сами: как создать значение, как получить производное и как выполнить побочное действие. К концу модуля читатель умеет:

- создавать `signal`, менять его через `set` и `update`;
- выводить зависимые значения через `computed` и понимать их ленивость и кэш;
- применять `effect` и `linkedSignal` и знать, когда они срабатывают.

## Модель: ячейки таблицы

Сигнал похож на ячейку электронной таблицы: в одной ячейке лежит число, в другой — формула, которая ссылается на первую. Изменишь число — формула пересчитается. **Сигнал** (signal) — значение, чтение которого запоминается; **computed** — формула из других сигналов, вычисляемая при чтении и хранящая результат; **effect** — действие, которое выполняется заново, когда меняются прочитанные в нём сигналы. Angular узнаёт, какие места шаблона читают какой сигнал, и обновляет только их.

```mermaid
flowchart LR
  P["unitPrice (signal)"] --> S["subtotal (computed)"]
  Q["quantity (signal)"] --> S
  S --> D["discount (computed)"]
  S --> T["total (computed)"]
  D --> T
  T --> E["effect / template"]
```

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

## Сценарий: сумма заказа и скидка

Цена и количество — сигналы, подытог, скидка и итог — вычисляемые значения (`computed`), аналитику заменяет `effect`, а выбор службы доставки — `linkedSignal`: он следует за списком, но пользователь может перезаписать значение.

```ts
import { computed, effect, linkedSignal, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// State: the cart of an order
const unitPrice = signal(25);
const quantity = signal(2);

// Derived values: recomputed lazily and cached
const subtotal = computed(() => {
  console.log('  computing subtotal');
  return unitPrice() * quantity();
});
const discount = computed(() => (subtotal() >= 100 ? subtotal() * 0.1 : 0));
const total = computed(() => subtotal() - discount());

// A value that follows another signal but can be overridden
const carriers = signal(['post', 'courier']);
const carrier = linkedSignal(() => carriers()[0]);

// An effect: a side effect that runs later, as part of change detection
TestBed.runInInjectionContext(() => {
  effect(() => console.log(`  effect: total is ${total()}`));
});

console.log('1. nothing read yet'); // no "computing" line: computed is lazy
TestBed.tick();
console.log('2. total =', total(), '| read again =', total()); // cached

quantity.set(3);
quantity.set(5);
console.log('3. changed twice, effect has not run yet');
TestBed.tick();
console.log('4. discount =', discount());

carrier.set('courier');
console.log('5. carrier chosen by the user:', carrier());
carriers.set(['pickup', 'courier']);
console.log('6. the list changed, carrier resets to', carrier());

```

```text
1. nothing read yet
  computing subtotal
  effect: total is 50
2. total = 50 | read again = 50
3. changed twice, effect has not run yet
  computing subtotal
  effect: total is 112.5
4. discount = 12.5
5. carrier chosen by the user: courier
6. the list changed, carrier resets to pickup
```

### Разбор

- Строка `1.` идёт без строки `computing subtotal`: `computed` ленив и вычисляется при первом чтении, а не при объявлении. Подытог посчитан позже, при `TestBed.tick()`: запустился `effect`, прочитал `total()` и тем самым вызвал вычисление.
- В пункте `2.` подытог не пересчитывается: оба чтения `total()` берутся из кэша.
- Пункт `3.`: после двух записей `quantity` эффект ещё не сработал; он запускается при `TestBed.tick()` и видит только последнее значение, `5`, — промежуточное `3` потеряно.
- Пункт `4.`: подытог 125 больше 100, скидка 12.5, итог 112.5.
- Пункты `5.` и `6.`: `linkedSignal` хранит выбор пользователя, пока список не изменился; после замены списка значение сбрасывается на первый элемент.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| хранить значение компонента | `signal` | поле класса: изменение не заметит шаблон |
| значение, выводимое из других | `computed` | `effect`, который пишет в другой сигнал |
| значение, которое следует за источником, но его можно перезаписать | `linkedSignal` | `computed` (он только для чтения) |
| журнал, запись в `localStorage`, вызов внешней библиотеки | `effect` | изменение состояния внутри `effect` |
| поток событий во времени (ввод, таймер) | [RxJS](../../../rxjs/overview.ru.md) | сигнал |

Сравнение с аналогами: Сигналы Angular близки к `useState` и `useMemo` из [React](../../../react/modules/03-state-and-events/basics.ru.md), но без списка зависимостей: зависимости собираются по чтениям сами. От [RxJS](../../../rxjs/modules/07-subjects-and-sharing/basics.ru.md) отличаются тем, что у сигнала всегда есть текущее значение и нет времени между значениями. Мост между ними — в [модуле 10](../10-rxjs-in-angular/basics.ru.md).

## Попробуйте сами

1. Что выведет пункт 3 сценария, если записать `quantity.set(3)` и вызвать `TestBed.tick()` до `set(5)`?
2. Почему `tags().push('b')` не обновляет `computed` из раздела «Заменять, а не изменять»?
3. Можно ли записать значение в `computed`?

<details>
<summary>Ответы</summary>

1. Эффект сработает дважды: на `3` с итогом 75 и на `5` с итогом 112.5, потому что между записями запустилась проверка изменений.
2. Сравнение идёт по ссылке (`Object.is`): тот же массив — то же значение, подписчиков не уведомляют. Нужен новый массив: `update((list) => [...list, 'b'])`.
3. Нет: `computed` только читается. Если значение должно быть и производным, и перезаписываемым, берут `linkedSignal`.

</details>

## Итоги

- `signal` хранит значение; `set` присваивает, `update` выводит новое из старого.
- `computed` ленив и кэшируется: пересчёт при первом чтении после изменения зависимости.
- Сигналы сравниваются по ссылке, поэтому массивы и объекты заменяют, а не изменяют.
- `effect` запускается позже, при проверке изменений, и видит только последнее значение.
- `linkedSignal` следует за источником, пока пользователь не перезапишет значение.

**Дальше:** сигналы живут внутри компонента. Как передать значение потомку и получить событие обратно — в [модуле 04](../04-component-interaction/basics.ru.md).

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
