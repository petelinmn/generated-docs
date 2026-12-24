---
title: "11 · Управление состоянием: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 11 · Управление состоянием: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 05](../05-dependency-injection/basics.ru.md) сервис делился между компонентами, а в [модуле 03](../03-signals/basics.ru.md) состояние жило в сигналах. Теперь вопрос шире: где хранить состояние, чтобы приложение не запуталось. К концу модуля читатель умеет:

- выбирать место для состояния: компонент, сервис или хранилище;
- строить хранилище на сигналах с закрытой записью и не дублировать данные;
- описать простое хранилище на `signalStore` из `@ngrx/signals`.

## Модель: чья это кладовая

**Состояние** (state) — данные, от которых зависит вид приложения: корзина, текущий пользователь, фильтры. Правило одно: состояние живёт как можно ближе к тем, кто его использует, и у каждого значения один владелец. Номер страницы в пагинации нужен одному компоненту — пусть лежит в нём. Корзину читают шапка и каталог — нужен сервис. Сложную логику с несколькими полями и вычисляемыми значениями оформляют **хранилищем** (store): состояние, производные значения и методы изменения лежат в одном месте, а запись закрыта снаружи.

```mermaid
flowchart TD
  L["local: signal in a component"] --> S["shared: signal in a service"]
  S --> T["store: SignalStore with state, computed, methods"]
  T -.-> C1["CartBadge reads"]
  T -.-> C2["Catalog calls add / remove"]
```

## В компоненте

```ts
import { Component, computed, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-pager',
  template: `<button (click)="page.set(page() + 1)">next</button> {{ label() }}`,
})
class Pager {
  protected readonly page = signal(1); // nobody else needs this
  protected readonly label = computed(() => `page ${this.page()}`);
}

const fixture = await render(Pager);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<button>next</button> page 2
```

## В сервисе

```ts
import { computed, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type Item = { id: number; name: string; price: number };

@Service()
class CartStore {
  private readonly state = signal<{ items: readonly Item[] }>({ items: [] });

  readonly items = computed(() => this.state().items);
  readonly total = computed(() => this.items().reduce((sum, i) => sum + i.price, 0));

  add(item: Item): void {
    this.state.update((s) => ({ ...s, items: [...s.items, item] }));
  }

  remove(id: number): void {
    this.state.update((s) => ({ ...s, items: s.items.filter((i) => i.id !== id) }));
  }
}

const cart = TestBed.inject(CartStore);
cart.add({ id: 1, name: 'tea', price: 3 });
cart.add({ id: 2, name: 'jam', price: 4 });
console.log(cart.items().length, cart.total());
cart.remove(1);
console.log(cart.items().map((i) => i.name).join(), cart.total());
```

```text
2 7
jam 4
```

Записываемый сигнал приватный: менять состояние можно только методами.

## Не дублируйте данные

```ts
import { computed, linkedSignal, signal } from '@angular/core';

const products = signal([{ id: 1, name: 'tea' }, { id: 2, name: 'jam' }]);

// Store the id, derive the object: there is only one copy of the data.
const selectedId = signal(1);
const selected = computed(() => products().find((p) => p.id === selectedId()));

console.log(selected()?.name);
products.update((list) => list.map((p) => (p.id === 1 ? { ...p, name: 'green tea' } : p)));
console.log(selected()?.name);

// A draft that resets when another product is selected.
const draft = linkedSignal(() => selected()?.name ?? '');
draft.set('edited');
console.log(draft(), '|', selected()?.name);
selectedId.set(2);
console.log(draft());
```

```text
tea
green tea
edited | green tea
jam
```

## Первый SignalStore

Пакет ставится командой `npm install @ngrx/signals`.

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';

type State = { todos: readonly string[]; filter: string };
const initial: State = { todos: [], filter: '' };

const TodoStore = signalStore(
  { providedIn: 'root' },
  withState(initial),
  withComputed(({ todos, filter }) => ({
    visible: computed(() => todos().filter((t) => t.includes(filter()))),
  })),
  withMethods((store) => ({
    add(todo: string): void {
      patchState(store, (state) => ({ todos: [...state.todos, todo] }));
    },
    search(filter: string): void {
      patchState(store, { filter });
    },
  })),
);

const store = TestBed.inject(TodoStore);
store.add('buy tea');
store.add('call Ann');
console.log(store.todos().length, store.visible().join());
store.search('tea');
console.log(store.visible().join());
```

```text
2 buy tea,call Ann
buy tea
```

## Сценарий: общая корзина магазина

Корзину читают и меняют два далёких компонента: каталог добавляет товары, значок в шапке показывает количество и сумму. Состояние живёт в одном `SignalStore` из `@ngrx/signals`: поля состояния, вычисляемые значения и методы-изменения объявлены вместе.

```ts
import { Component, computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { render, html } from './harness';

type Item = { id: number; title: string; price: number; qty: number };

// One store for the whole cart: state, derived values and the only ways to change it
const CartStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as readonly Item[] }),
  withComputed(({ items }) => ({
    count: computed(() => items().reduce((n, i) => n + i.qty, 0)),
    total: computed(() => items().reduce((sum, i) => sum + i.price * i.qty, 0)),
  })),
  withMethods((store) => ({
    add(item: Omit<Item, 'qty'>): void {
      patchState(store, (s) => {
        const found = s.items.find((i) => i.id === item.id);
        return {
          items: found
            ? s.items.map((i) => (i.id === item.id ? { ...i, qty: i.qty + 1 } : i))
            : [...s.items, { ...item, qty: 1 }],
        };
      });
    },
    remove(id: number): void {
      patchState(store, (s) => ({ items: s.items.filter((i) => i.id !== id) }));
    },
  })),
);

@Component({ selector: 'app-cart-badge', template: `<b>{{ cart.count() }} pcs, {{ cart.total() }} $</b>` })
class CartBadge {
  protected readonly cart = inject(CartStore);
}

@Component({
  selector: 'app-catalog',
  template: `
    <button (click)="cart.add({ id: 1, title: 'Tea', price: 5 })">Tea</button>
    <button (click)="cart.add({ id: 2, title: 'Jam', price: 8 })">Jam</button>
    <button (click)="cart.remove(1)">Drop tea</button>
  `,
})
class Catalog {
  protected readonly cart = inject(CartStore);
}

@Component({ selector: 'app-root', imports: [CartBadge, Catalog], template: `<app-cart-badge /><app-catalog />` })
class App {}

const fixture = await render(App);
const [tea, jam, drop] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
const badge = () => (fixture.nativeElement as HTMLElement).querySelector('b')!.textContent;

console.log('0.', badge());
for (const [label, button] of [['tea', tea], ['tea', tea], ['jam', jam], ['drop tea', drop]] as const) {
  button.click();
  await fixture.whenStable();
  console.log(`${label}:`, badge());
}
const store = fixture.debugElement.injector.get(CartStore);
console.log(JSON.stringify(store.items()));

```

```text
0. 0 pcs, 0 $
tea: 1 pcs, 5 $
tea: 2 pcs, 10 $
jam: 3 pcs, 18 $
drop tea: 1 pcs, 8 $
[{"id":2,"title":"Jam","price":8,"qty":1}]
```

### Разбор

- Начальное состояние пусто: `0 pcs, 0 $`.
- Два нажатия «Tea» не добавили вторую строку, а увеличили `qty`: метод `add` ищет позицию и заменяет её копией, поэтому после двух нажатий `2 pcs, 10 $`.
- «Jam» добавил новую строку (`3 pcs, 18 $`), а «Drop tea» убрал строку целиком (`1 pcs, 8 $`).
- Компоненты обмениваются данными через хранилище, не зная друг о друге; `patchState` — единственный способ записи, поэтому все изменения проходят через методы `add` и `remove`.
- Последняя строка показывает итоговое состояние: массив с одной позицией `Jam`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| состояние одного компонента (номер страницы, открыта ли панель) | `signal` в компоненте | сервис |
| корзина, пользователь, настройки для нескольких компонентов | сервис с сигналами | локальные копии и передача входами |
| сложное состояние с несколькими полями, производными значениями, правилами изменения | `signalStore` | россыпь независимых сигналов |
| выбранный элемент списка | хранить `id` и вычислять объект (`computed`) | копия объекта: она устареет |
| состояние адреса (фильтры, вкладки) | параметры маршрута ([модуль 07](../07-routing/basics.ru.md)) | сервис |

Сравнение с аналогами: Сервис с сигналами достаточен для большинства приложений; `SignalStore` добавляет единый вид и расширения. Старый NgRx Store с действиями и редьюсерами нужен при строгой истории событий и больших командах (см. [продвинутую теорию](advanced.ru.md)). В [React](../../../react/modules/08-context-and-reducers/basics.ru.md) похожую задачу решают контекст и редьюсер, а в [Blazor](../../../blazor/overview.ru.md) — каскадные параметры и сервисы.

## Попробуйте сами

1. Что покажет значок после сценария, если вместо «Drop tea» нажать «Jam» ещё раз?
2. Почему хранить в состоянии `selectedId`, а не копию выбранного объекта?
3. Что изменится, если сделать записываемый сигнал состояния открытым (`public`)?

<details>
<summary>Ответы</summary>

1. `4 pcs, 26 $`: после двух чаёв (10 $) и двух варений (16 $) в корзине 4 штуки и 26 $.
2. Объект в списке заменяется копией при обновлении; копия в другом месте останется старой. Идентификатор неизменен, а объект вычисляется по нему из актуального списка (см. «Не дублируйте данные»).
3. Любой компонент сможет записать в состояние в обход методов, и правила изменения (например, объединение одинаковых позиций) перестанут быть единственным путём.

</details>

## Итоги

- Состояние хранят как можно ближе к тем, кто его использует: компонент, затем сервис, затем хранилище.
- Записываемый сигнал закрыт, а наружу выставляются чтение и методы-изменения.
- Данные не дублируют: хранят `id`, а объект вычисляют через `computed`.
- `signalStore` объединяет `withState`, `withComputed` и `withMethods`; запись идёт через `patchState`.
- Состояние обновляют новым объектом, а не мутацией на месте.

**Дальше:** состояние и шаблоны связаны через проверку изменений. Когда именно шаблон обновляется и как не тратить на это время — в [модуле 12](../12-change-detection/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [Контекст и редьюсеры в React](../../../react/modules/08-context-and-reducers/overview.ru.md)

## Источники

- [SignalStore](https://ngrx.io/guide/signals/signal-store)
- [NgRx source](https://github.com/ngrx/platform/tree/main/modules/signals)
- [Signals](https://angular.dev/guide/signals)
