---
title: "12 · Обнаружение изменений: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 12 · Обнаружение изменений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 03](../03-signals/basics.ru.md) сигналы сообщали шаблону об изменениях, а в [модуле 11](../11-state-management/basics.ru.md) состояние жило в хранилищах. Здесь разобрано, как Angular решает, что шаблон нужно перерисовать. К концу модуля читатель умеет:

- объяснить, почему запись в обычное поле не обновляет экран, а запись в сигнал — обновляет;
- находить случаи, когда изменение произошло вне отслеживания (таймер, мутация объекта);
- выбирать источник изменений: сигнал, вход, `async`.

## Модель: звонок вместо наблюдателя

**Обнаружение изменений** (change detection) — процесс, в котором Angular сверяет шаблон с состоянием и обновляет страницу. Angular не следит за каждым полем: он ждёт **уведомления**. Источники уведомлений: чтение и запись сигнала, которые шаблон прочитал; новое значение входа (сравнивается по ссылке); событие, на которое подписан сам шаблон (`(click)`); конвейер `async`. Если изменение случилось вне этих источников (поле класса из таймера, мутация объекта), никто не позвонил, и экран устарел.

```mermaid
flowchart LR
  A["signal.set"] -->|"notify"| C["view marked dirty"]
  B["input: new reference"] -->|"notify"| C
  E["(click) in template"] -->|"notify"| C
  P["async pipe: markForCheck"] -->|"notify"| C
  X["plain field, setTimeout"] -. "silence" .-> C
  C --> R["re-evaluate this template only"]
```

## Уведомление, а не наблюдение

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-demo', template: `{{ plain }} / {{ reactive() }}` })
class Demo {
  plain = 'old';
  readonly reactive = signal('old');
}

const fixture = await render(Demo);
const demo = fixture.componentInstance;

demo.plain = 'new'; // nothing tells Angular about it
await fixture.whenStable();
console.log(html(fixture));

demo.reactive.set('new'); // schedules a check of this view
await fixture.whenStable();
console.log(html(fixture));
```

```text
old / old
new / new
```

## Обработчики событий

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-demo',
  template: `<button (click)="now()">{{ a }}</button> <button (click)="later()">{{ b }}</button>`,
})
class Demo {
  a = 'a0';
  b = 'b0';
  now() {
    this.a = 'a1'; // the listener itself marks the view
  }
  later() {
    setTimeout(() => (this.b = 'b1'), 5); // changes after the check
  }
}

const fixture = await render(Demo);
const [first, second] = (fixture.nativeElement as HTMLElement).querySelectorAll('button');
const wait = () => new Promise((resolve) => setTimeout(resolve, 20));

first.click();
await wait();
console.log(html(fixture));
second.click();
await wait();
console.log(html(fixture), '| field:', fixture.componentInstance.b);
```

```text
<button>a1</button><button>b0</button>
<button>a1</button><button>b0</button> | field: b1
```

Поле `b` изменилось, но на экране старое значение.

## Входы сравниваются по ссылке

```ts
import { Component, input, signal } from '@angular/core';
import { render, html } from './harness';

type User = { name: string };

@Component({ selector: 'app-card', template: `<p>{{ user().name }}</p>` })
class Card {
  readonly user = input.required<User>();
}

@Component({ selector: 'app-page', imports: [Card], template: `<app-card [user]="user()" />` })
class Page {
  readonly user = signal<User>({ name: 'Ann' });
}

const fixture = await render(Page);
const page = fixture.componentInstance;

page.user().name = 'Bob'; // same object, nothing is notified
await fixture.whenStable();
console.log(html(fixture));

page.user.update((u) => ({ ...u, name: 'Cid' })); // a new reference
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-card><p>Ann</p></app-card>
<app-card><p>Cid</p></app-card>
```

## AsyncPipe

```ts
import { AsyncPipe } from '@angular/common';
import { Component } from '@angular/core';
import { Subject } from 'rxjs';
import { render, html } from './harness';

@Component({ selector: 'app-feed', imports: [AsyncPipe], template: `[{{ news$ | async }}]` })
class Feed {
  readonly news$ = new Subject<string>();
}

const fixture = await render(Feed);
console.log(html(fixture));
fixture.componentInstance.news$.next('release'); // the pipe calls markForCheck
await fixture.whenStable();
console.log(html(fixture));
```

```text
[]
[release]
```

## Сценарий: табло заказа и перерисовка

Табло заказа состоит из трёх частей: статус и сумма — компоненты с сигналами, а `Board` хранит обычное поле `note`. Функция `mark` вызывается из шаблонов и записывает, какие шаблоны были вычислены заново после каждого изменения.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

const evaluated: string[] = [];
const mark = (name: string) => { evaluated.push(name); return name; };
const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

@Component({ selector: 'app-status', template: `<i>{{ mark('status') }}: {{ status() }}</i>` })
class Status {
  readonly status = signal('new');
  protected readonly mark = mark;
}

@Component({ selector: 'app-total', template: `<b>{{ mark('total') }}: {{ total() }}</b>` })
class Total {
  readonly total = signal(100);
  protected readonly mark = mark;
}

@Component({
  selector: 'app-board',
  imports: [Status, Total],
  template: `<app-status /><app-total /> <u>{{ mark('board') }}: {{ note }}</u>`,
})
class Board {
  note = 'draft';                         // a plain field, not a signal
  protected readonly mark = mark;
}

const fixture = await render(Board);
const [status, total] = [fixture.debugElement.children[0].componentInstance as Status, fixture.debugElement.children[1].componentInstance as Total];
const step = async (label: string, change: () => void) => {
  evaluated.length = 0;
  change();
  await fixture.whenStable();
  await sleep(10);
  console.log(`${label}: re-evaluated [${evaluated.join(', ')}]`);
};

console.log('first render: evaluated [' + evaluated.join(', ') + ']');
await step('1. status.set("paid")', () => status.status.set('paid'));
await step('2. total.set(120)     ', () => total.total.set(120));
await step('3. board.note = "x"   ', () => { fixture.componentInstance.note = 'x'; });
await step('4. same value again   ', () => status.status.set('paid'));
console.log(html(fixture));

```

```text
first render: evaluated [board, status, total]
1. status.set("paid"): re-evaluated [status]
2. total.set(120)     : re-evaluated [total]
3. board.note = "x"   : re-evaluated []
4. same value again   : re-evaluated []
<app-status><i>status: paid</i></app-status><app-total><b>total: 120</b></app-total><u>board: draft</u>
```

### Разбор

- При первом показе вычислены все три шаблона.
- Шаг 1: изменение сигнала статуса помечает только компонент `Status`; остальные не затронуты.
- Шаг 2: то же для `Total`.
- Шаг 3: запись в обычное поле не уведомляет Angular: шаблон `Board` не вычислялся и на экране остаётся `draft`, хотя значение поля уже `x`.
- Шаг 4: запись того же значения в сигнал не вызывает обновления: изменения нет.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| значение, которое меняется и показывается | `signal` | обычное поле: экран не обновится |
| данные от родителя | вход, новая ссылка на объект | мутация объекта на месте |
| данные из потока | `async` или `toSignal` ([модуль 10](../10-rxjs-in-angular/basics.ru.md)) | поле, которое пишет `subscribe` |
| изменение из таймера, сторонней библиотеки | запись в сигнал | запись в поле |
| подозрение на лишние перерисовки | профилирование (см. [производительность](../15-performance/basics.ru.md)) | оптимизация вслепую |

Сравнение с аналогами: В [React](../../../react/modules/11-performance/basics.ru.md) перерисовка запускается самим `setState`, и вся ветка выполняется заново; Angular перерисовывает только шаблоны, которые читали изменившиеся сигналы. Старый способ работал через `zone.js`, который перехватывал все таймеры и события и запускал проверку всего дерева; в новых проектах Angular работает без него (zoneless), и обновление зависит только от сигналов и перечисленных уведомлений.

## Попробуйте сами

1. Что покажет экран после шага 3 сценария, если сразу после него вызвать `fixture.detectChanges()`?
2. Почему мутация `user().name = 'Bob'` не обновила карточку в разделе «Входы сравниваются по ссылке»?
3. Что изменится, если у `Board` сделать `note` сигналом?

<details>
<summary>Ответы</summary>

1. По-прежнему `board: draft`: шаблон `Board` не помечен как требующий проверки, и принудительный вызов его не пересчитывает (проверено запуском). Поле нужно заменить сигналом.
2. Ссылка на объект не изменилась, поэтому вход не получил уведомления. Обновление через `update((u) => ({ ...u, name }))` создаёт новый объект, и входной сигнал уведомляется.
3. Шаг 3 вызовет `board` в списке перевычисленных шаблонов, и на экране будет `x`.

</details>

## Итоги

- Angular не наблюдает за полями: экран обновляют уведомления.
- Источники уведомлений: сигналы, входы с новой ссылкой, события шаблона и `async`.
- Запись в обычное поле, в том числе из таймера, экран не обновляет.
- Объекты заменяют новыми, а не изменяют на месте.
- Затрагиваются только шаблоны, которые читали изменившийся сигнал.

**Дальше:** приложение обновляется правильно, а как проверить, что оно работает? Тесты компонентов и зависимостей — в [модуле 13](../13-testing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [10 · RxJS в Angular](../../modules/10-rxjs-in-angular/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)

## Источники

- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [afterNextRender](https://angular.dev/api/core/afterNextRender)
- [PendingTasks](https://angular.dev/api/core/PendingTasks)
