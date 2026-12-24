---
title: "19 · Архитектура приложения: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 19 · Архитектура приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Предыдущие модули давали по одному инструменту: компоненты, сервисы, маршруты, запросы. Когда файлов становятся сотни, нужны правила, где что лежит и кто за что отвечает. К концу модуля читатель умеет:

- раскладывать приложение по папкам функций, а не по типам файлов;
- делить функцию на роли: доступ к данным, состояние, контейнер, представление;
- следовать правилам оформления классов из официального руководства по стилю.

## Модель: цеха на заводе

Приложение — завод, а **функция** (feature) — цех: «Заказы», «Корзина», «Профиль». Всё, что нужно цеху, лежит в его папке: страницы, компоненты, хранилище, доступ к данным, тесты. Общее для нескольких цехов (кнопка, формат даты) лежит в `shared/`. Внутри цеха у каждого класса одна роль: **доступ к данным** (api) знает адреса и форматы запросов; **хранилище** (store) держит состояние и правила; **представление** (presentational component) принимает данные входами и отправляет события; **контейнер** (container) соединяет хранилище с представлением. Зависимости идут в одну сторону: вид ← контейнер ← хранилище ← api.

```mermaid
flowchart LR
  P["OrderList (presentational)"] -- "event pay" --> C["OrdersPage (container)"]
  C -- "inputs" --> P
  C --> S["OrdersStore (state, rules)"]
  S --> A["OrdersApi (HTTP)"]
  A --> N["server"]
```

## Папки по функциональности

```text
src/app/
├── app.ts, app.config.ts, app.routes.ts
├── cart/
│   ├── cart-page.ts
│   ├── cart-store.ts
│   └── cart-store.spec.ts
├── orders/
└── shared/
```

Файл называют по главному имени в нём через дефис (`cart-store.ts`), тест лежит рядом. Папки `components`, `services` и файлы `utils.ts` style guide советует не заводить.

## Отображение и связь с состоянием

```ts
import { Component, computed, inject, input, output, Service, signal } from '@angular/core';
import { render } from './harness';

type Task = { id: number; title: string; done: boolean };

@Service()
class Tasks {
  private readonly list = signal<readonly Task[]>([{ id: 1, title: 'write', done: false }]);
  readonly all = this.list.asReadonly();
  readonly left = computed(() => this.list().filter((t) => !t.done).length);
  complete(id: number): void {
    this.list.update((l) => l.map((t) => (t.id === id ? { ...t, done: true } : t)));
  }
}

// Presentational: inputs in, events out, no services.
@Component({
  selector: 'app-task-list',
  template: `@for (t of tasks(); track t.id) {
    <button (click)="done.emit(t.id)">{{ t.title }}{{ t.done ? ' ✓' : '' }}</button>
  }`,
})
class TaskList {
  readonly tasks = input.required<readonly Task[]>();
  readonly done = output<number>();
}

// Container: connects the view to the state.
@Component({
  selector: 'app-tasks-page',
  imports: [TaskList],
  template: `<p>left: {{ store.left() }}</p><app-task-list [tasks]="store.all()" (done)="store.complete($event)" />`,
})
class TasksPage {
  protected readonly store = inject(Tasks);
}

const fixture = await render(TasksPage);
const el = fixture.nativeElement as HTMLElement;
console.log(el.textContent!.trim());
el.querySelector('button')!.click();
await fixture.whenStable();
console.log(el.textContent!.trim());
```

```text
left: 1write
left: 0write ✓
```

## Правила для классов

| Правило style guide | Зачем |
|---|---|
| `inject()` вместо параметров конструктора | читаемость и типы |
| входы, выходы, запросы и зависимости — в начале класса | видно устройство |
| `protected` для того, что читает только шаблон | публичное — это API |
| `readonly` для `input`, `output`, запросов | их не переприсваивают |
| имя обработчика по действию: `save()`, а не `onClick()` | смысл в шаблоне |
| `[class.x]` вместо `NgClass` | проще и дешевле |

## Сценарий: функция «Заказы» из четырёх файлов

Функция «Заказы» разделена на роли: `OrdersApi` знает адреса запросов, `OrdersStore` хранит состояние и правила, `OrderList` только показывает данные, а `OrdersPage` соединяет хранилище с видом. Комментарии `---` обозначают файлы папки `orders/`. Сервер подменён `HttpTestingController`.

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, Service, computed, inject, input, output, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { render, html } from './harness';

// --- orders/order.ts: the data type of the feature
type Order = { id: number; title: string; paid: boolean };

// --- orders/orders-api.ts: the only place that knows the URL
@Service()
class OrdersApi {
  private readonly http = inject(HttpClient);
  load = () => this.http.get<Order[]>('/api/orders');
  pay = (id: number) => this.http.post<Order>(`/api/orders/${id}/pay`, {});
}

// --- orders/orders-store.ts: state and rules of the feature
@Service()
class OrdersStore {
  private readonly api = inject(OrdersApi);
  private readonly list = signal<readonly Order[]>([]);
  readonly orders = this.list.asReadonly();
  readonly unpaid = computed(() => this.list().filter((o) => !o.paid).length);

  refresh(): void {
    this.api.load().subscribe((orders) => this.list.set(orders));
  }
  pay(id: number): void {
    this.api.pay(id).subscribe((paid) => this.list.update((l) => l.map((o) => (o.id === id ? paid : o))));
  }
}

// --- orders/order-list.ts: presentational, knows nothing about the store or HTTP
@Component({
  selector: 'app-order-list',
  template: `@for (o of orders(); track o.id) {
    <button (click)="pay.emit(o.id)">{{ o.title }}{{ o.paid ? ' (paid)' : '' }}</button>
  }`,
})
class OrderList {
  readonly orders = input.required<readonly Order[]>();
  readonly pay = output<number>();
}

// --- orders/orders-page.ts: container, connects the store with the view
@Component({
  selector: 'app-orders-page',
  imports: [OrderList],
  template: `<p>unpaid: {{ store.unpaid() }}</p><app-order-list [orders]="store.orders()" (pay)="store.pay($event)" />`,
})
class OrdersPage {
  protected readonly store = inject(OrdersStore);
  constructor() { this.store.refresh(); }
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);

const fixture = await render(OrdersPage);
backend.expectOne('/api/orders').flush([{ id: 1, title: 'Tea', paid: false }, { id: 2, title: 'Jam', paid: false }]);
await fixture.whenStable();
console.log('1.', html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
backend.expectOne('/api/orders/1/pay').flush({ id: 1, title: 'Tea', paid: true });
await fixture.whenStable();
console.log('2.', html(fixture));

```

```text
1. <p>unpaid: 2</p><app-order-list><button>Tea</button><button>Jam</button></app-order-list>
2. <p>unpaid: 1</p><app-order-list><button>Tea (paid)</button><button>Jam</button></app-order-list>
```

### Разбор

- Страница при создании вызвала `store.refresh()`; запрос `GET /api/orders` ушёл, ответ положил два заказа в хранилище, и вид показал `unpaid: 2` и две кнопки.
- Нажатие по «Tea» прошло цепочку «вид → событие `pay` → страница → `store.pay` → `api.pay`»; ответ `POST /api/orders/1/pay` заменил заказ в списке, и счётчик стал `unpaid: 1`.
- `OrderList` не знает ни про `OrdersStore`, ни про `HttpClient`: он принимает вход и отправляет событие, поэтому его проверяют, передав массив, без сервера и хранилища.
- Изменение формата адреса затронет только `OrdersApi`, а правил расчёта — только `OrdersStore`: у каждого файла одна причина для изменения.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| приложение из нескольких областей и команды | папки функций и общая `shared/` | папки `components/`, `services/`: связанные файлы разбросаны |
| переиспользуемый вид (таблица, карточка) | компонент-представление: входы и выходы | компонент, который сам ходит на сервер |
| логика, нужная нескольким страницам одной функции | хранилище или сервис функции | поля в компоненте и копирование |
| код, нужный всем функциям (формат даты) | `shared/` | в одной из функций |
| небольшое приложение на две страницы | один уровень папок | разбиение на слои «на вырост» |

Сравнение с аналогами: Деление на «умные» контейнеры и «глупые» представления знакомо по [React](../../../react/modules/08-context-and-reducers/basics.ru.md); принципы зависимостей и тестируемости описаны в [модулях проектирования](../../../software-design/modules/14-designing-for-testability/basics.ru.md) и [внедрении зависимостей](../../../software-design/modules/07-dependency-injection/basics.ru.md). Для самых больших систем структуру усиливают границами между функциями (см. [продвинутую теорию](advanced.ru.md)).

## Попробуйте сами

1. Какие файлы изменятся, если сервер сменит адрес `/api/orders` на `/api/v2/orders`?
2. Почему `OrderList` проще проверять, чем `OrdersPage`?
3. Где в такой структуре место функции форматирования даты, которая нужна и «Заказам», и «Корзине»?

<details>
<summary>Ответы</summary>

1. Только `OrdersApi`: адрес знает только он, остальные роли получают данные через его методы.
2. У `OrderList` только входы и выходы: тест передаёт массив и проверяет событие; для `OrdersPage` нужны хранилище и запросы.
3. В `shared/`: общее для нескольких функций; функции друг от друга не зависят.

</details>

## Итоги

- Папки по функциям: всё, что относится к «Заказам», рядом; общее — в `shared/`.
- Роли в функции: api, хранилище, контейнер, представление; зависимости идут в одну сторону.
- Представление знает только входы и выходы и поэтому легко проверяется и переиспользуется.
- Правила оформления классов: `inject()`, `protected` для членов шаблона, `readonly` для входов и выходов.
- Файл называется по основному идентификатору через дефис, тест лежит рядом.

**Дальше:** остался взгляд под капот: как компилятор превращает шаблоны в код и как обновлять проект между версиями — в [модуле 20](../20-internals-and-migration/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [11 · Управление состоянием](../../modules/11-state-management/overview.ru.md)
- [17 · Динамические компоненты и DI](../../modules/17-dynamic-components-and-advanced-di/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)
