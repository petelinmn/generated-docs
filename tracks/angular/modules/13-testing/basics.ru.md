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
updated: 2026-12-08
---

# 13 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первый тест, сервис, входы и выходы.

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
