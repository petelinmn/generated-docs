---
title: "13 · Тестирование: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-24
---

# 13 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Предыдущие модули создавали код, а этот проверяет его. К концу модуля читатель умеет:

- написать тест компонента и сервиса в файле `*.spec.ts` и прочитать отчёт о падении;
- подменить зависимость в `TestBed` и не обращаться к настоящему серверу;
- передать компоненту вход и поймать его событие через `inputBinding` и `outputBinding`.

## Модель: стенд для проверки

**Тест** — программа, которая создаёт часть приложения в изолированной среде, выполняет действие и сравнивает результат с ожидаемым. `TestBed` — стенд: он собирает инжектор ([модуль 05](../05-dependency-injection/basics.ru.md)) и создаёт компоненты, как это делает приложение, но с подменами. Тест устроен в три шага: подготовить (arrange), выполнить (act), проверить (assert). Тестовый раннер Vitest находит файлы `*.spec.ts`, запускает каждый `it` отдельно и показывает ожидаемое и полученное значение при падении.

```mermaid
flowchart LR
  A["TestBed: providers with fakes"] --> B["create service / component"]
  B --> C["act: call a method, click"]
  C --> D["assert: expect(...)"]
  D --> E["new injector for the next test"]
```

## Первый тест компонента

Файл называется `*.spec.ts`; `describe`, `it`, `expect` и `vi` доступны без импорта.

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-counter', template: `<button (click)="n.set(n() + 1)">{{ n() }}</button>` })
class Counter {
  readonly n = signal(0);
}

describe('Counter', () => {
  it('counts clicks', async () => {
    const fixture = TestBed.createComponent(Counter);
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;

    button.click();
    await fixture.whenStable();

    expect(button.textContent).toBe('1');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Counter > counts clicks
Test Files  1 passed (1)
Tests  1 passed (1)
```

## Как выглядит падение

```ts
describe('totals', () => {
  it('adds', () => {
    expect([1, 2]).toEqual([1, 3]);
  });
});
```

```text
× |my-app| src/demo.spec.ts > totals > adds
Test Files  1 failed (1)
Tests  1 failed (1)
AssertionError: expected [ 1, 2 ] to deeply equal [ 1, 3 ]
- Expected
+ Received
-   3,
+   2,
```

`Expected` — то, что ожидал тест, `Received` — то, что получено.

## Сервис

```ts
import { Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Cart {
  private readonly list = signal<number[]>([]);
  readonly items = this.list.asReadonly();
  add(price: number): void {
    if (price <= 0) throw new Error('price must be positive');
    this.list.update((l) => [...l, price]);
  }
}

describe('Cart', () => {
  let cart: Cart;
  beforeEach(() => (cart = TestBed.inject(Cart))); // a new injector for every test

  it('keeps added prices', () => {
    cart.add(5);
    expect(cart.items()).toEqual([5]);
  });

  it('starts empty again', () => {
    expect(cart.items()).toEqual([]);
  });

  it('rejects a bad price', () => {
    expect(() => cart.add(0)).toThrowError('price must be positive');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Cart > keeps added prices
✓ |my-app| src/demo.spec.ts > Cart > starts empty again
✓ |my-app| src/demo.spec.ts > Cart > rejects a bad price
Test Files  1 passed (1)
Tests  3 passed (3)
```

Каждый тест получает новый инжектор, поэтому состояние не протекает.

## Входы и выходы

```ts
import { Component, input, inputBinding, output, outputBinding, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-item', template: `<button (click)="removed.emit(name())">{{ name() }}</button>` })
class Item {
  readonly name = input.required<string>();
  readonly removed = output<string>();
}

describe('Item', () => {
  it('renders the input and emits the output', async () => {
    const name = signal('tea');
    const removed = vi.fn();
    const fixture = TestBed.createComponent(Item, {
      bindings: [inputBinding('name', name), outputBinding('removed', removed)],
    });
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;
    expect(button.textContent).toBe('tea');

    name.set('jam');
    await fixture.whenStable();
    button.click();

    expect(removed).toHaveBeenCalledExactlyOnceWith('jam');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Item > renders the input and emits the output
Test Files  1 passed (1)
Tests  1 passed (1)
```

## Pipe без TestBed

```ts
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'initials' })
class InitialsPipe implements PipeTransform {
  transform(name: string): string {
    return name.split(' ').map((part) => part[0]).join('');
  }
}

describe('InitialsPipe', () => {
  it.each([
    ['Ada Lovelace', 'AL'],
    ['Grace', 'G'],
  ])('%s -> %s', (name, expected) => {
    expect(new InitialsPipe().transform(name)).toBe(expected); // no TestBed needed
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > InitialsPipe > Ada Lovelace -> AL
✓ |my-app| src/demo.spec.ts > InitialsPipe > Grace -> G
Test Files  1 passed (1)
Tests  2 passed (2)
```

## Сценарий: тесты корзины и строки заказа

Тестируются сервис корзины с зависимостью от сервера скидок и компонент строки заказа. Реальный сервер скидок бросает исключение, поэтому тесты подменяют его провайдером `useValue`. Тесты запускаются Vitest; `describe`, `it`, `expect` и `vi` доступны без импортов.

`cart.spec.ts`:

```ts
import { Component, Service, computed, inject, input, inputBinding, output, outputBinding, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// The code under test
@Service()
class Discounts {
  rate(code: string): number {
    throw new Error('real server call');   // must never run in a unit test
  }
}

@Service()
class Cart {
  private readonly discounts = inject(Discounts);
  private readonly list = signal<number[]>([]);
  readonly items = this.list.asReadonly();
  readonly code = signal('');
  readonly total = computed(() => this.list().reduce((s, p) => s + p, 0) * (1 - this.discounts.rate(this.code())));

  add(price: number): void {
    if (price <= 0) throw new Error('price must be positive');
    this.list.update((l) => [...l, price]);
  }
}

@Component({ selector: 'app-line', template: `<button (click)="removed.emit(title())">{{ title() }}</button>` })
class Line {
  readonly title = input.required<string>();
  readonly removed = output<string>();
}

// The tests
describe('Cart', () => {
  let cart: Cart;
  beforeEach(() => {
    // replace the real dependency with a fake one
    TestBed.configureTestingModule({ providers: [{ provide: Discounts, useValue: { rate: (c: string) => (c === 'SALE' ? 0.1 : 0) } }] });
    cart = TestBed.inject(Cart);
  });

  it('sums prices without a code', () => {
    cart.add(40);
    cart.add(60);
    expect(cart.total()).toBe(100);
  });

  it('applies a discount by code', () => {
    cart.add(100);
    cart.code.set('SALE');
    expect(cart.total()).toBe(90);
  });

  it.each([0, -5])('rejects the price %s', (price) => {
    expect(() => cart.add(price)).toThrowError('price must be positive');
  });
});

describe('Line', () => {
  it('shows the title and reports a click', async () => {
    const title = signal('Tea');
    const removed = vi.fn();
    const fixture = TestBed.createComponent(Line, {
      bindings: [inputBinding('title', title), outputBinding('removed', removed)],
    });
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;
    expect(button.textContent).toBe('Tea');

    title.set('Jam');
    await fixture.whenStable();
    button.click();
    expect(removed).toHaveBeenCalledExactlyOnceWith('Jam');
  });
});

```

```text
 ✓ src/cart.spec.ts > Cart > sums prices without a code
 ✓ src/cart.spec.ts > Cart > applies a discount by code
 ✓ src/cart.spec.ts > Cart > rejects the price 0
 ✓ src/cart.spec.ts > Cart > rejects the price -5
 ✓ src/cart.spec.ts > Line > shows the title and reports a click
 Test Files  1 passed (1)
      Tests  5 passed (5)
```

### Разбор

- Четыре теста сервиса и один компонентный прошли. `it.each([0, -5])` породил два теста из одной записи.
- `beforeEach` создаёт для каждого теста новый инжектор: состояние корзины одного теста не попадает в другой.
- Провайдер `useValue` заменил `Discounts`: если бы подмена не сработала, настоящая реализация бросила бы `real server call`.
- `inputBinding` и `outputBinding` передают значения и слушателя без родительского компонента; `vi.fn()` записывает вызовы, а `toHaveBeenCalledExactlyOnceWith('Jam')` проверяет, что событие вызвано один раз с обновлённым значением входа.

## Когда что использовать

| Что тестировать | Подходит | Не подходит, лучше |
|---|---|---|
| логика сервиса и вычислений | модульный тест с `TestBed.inject` | тест через браузер |
| вид и поведение компонента | `TestBed.createComponent` и клики | проверка внутренних полей |
| чистый канал, функция | прямой вызов без `TestBed` | `TestBed`, он здесь не нужен |
| запросы к серверу | `HttpTestingController` ([модуль 08](../08-http/basics.ru.md)) | настоящий сервер в тесте |
| путь пользователя через несколько страниц | сквозной тест в браузере (Playwright, Cypress) | модульные тесты |

Сравнение с аналогами: Модульные тесты быстры и находят ошибки в логике, но не видят браузер: вёрстку и анимации они не проверяют. [Тесты в React](../../../react/modules/10-testing/basics.ru.md) строятся так же: отрисовать, подействовать, проверить; общие принципы — в [проектировании для тестируемости](../../../software-design/modules/14-designing-for-testability/basics.ru.md) и [тестировании в JavaScript](../../../javascript/modules/15-testing/basics.ru.md).

## Попробуйте сами

1. Что произойдёт, если убрать провайдер `useValue` из `beforeEach`?
2. Зачем каждому тесту свой инжектор?
3. Чем `vi.fn()` полезен в тесте события?

<details>
<summary>Ответы</summary>

1. Тесты суммы упадут с ошибкой `real server call`: сервис обратится к настоящей реализации `Discounts`. Подмена зависимости изолирует тест от сервера.
2. Состояние сервиса от одного теста не должно влиять на другой: иначе результат зависит от порядка запуска (см. раздел «Сервис»: «starts empty again»).
3. Функция запоминает вызовы и аргументы, так что можно проверить, что событие произошло и с каким значением.

</details>

## Итоги

- Тест создаёт часть приложения в `TestBed`, действует и сравнивает результат через `expect`.
- Для каждого теста создаётся новый инжектор: состояние не утекает между тестами.
- Зависимости подменяются провайдерами `useValue`; тест не обращается к настоящему серверу.
- `inputBinding` и `outputBinding` проверяют компонент без родителя.
- Чистые функции и каналы тестируют без `TestBed`.

**Дальше:** приложение работает и проверено, осталось сделать его красивым: стили, их изоляция и анимации — в [модуле 14](../14-styling-and-animations/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)
- [Тестирование в React](../../../react/modules/10-testing/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Testing overview](https://angular.dev/guide/testing)
- [Component testing scenarios](https://angular.dev/guide/testing/components-scenarios)
- [Component harnesses](https://angular.dev/guide/testing/component-harnesses-overview)
- [HTTP testing](https://angular.dev/guide/http/testing)
- [Vitest vi](https://vitest.dev/api/vi)
