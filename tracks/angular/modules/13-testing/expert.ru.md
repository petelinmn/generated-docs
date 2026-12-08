---
title: "13 · Тестирование: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# 13 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Component harness

Пакет: `npm install @angular/cdk`.

```ts
import { ComponentHarness } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-stepper',
  template: `<button class="minus" (click)="step(-1)">-</button>
    <output>{{ value() }}</output>
    <button class="plus" (click)="step(1)">+</button>`,
})
class Stepper {
  protected readonly value = signal(0);
  protected step(by: number): void {
    this.value.update((v) => v + by);
  }
}

// The only place that knows the component's markup.
class StepperHarness extends ComponentHarness {
  static hostSelector = 'app-stepper';
  private readonly plus = this.locatorFor('.plus');
  private readonly output = this.locatorFor('output');

  async increment(): Promise<void> {
    await (await this.plus()).click();
  }

  async value(): Promise<number> {
    return Number(await (await this.output()).text());
  }
}

describe('Stepper', () => {
  it('increments', async () => {
    const fixture = TestBed.createComponent(Stepper);
    const stepper = await TestbedHarnessEnvironment.harnessForFixture(fixture, StepperHarness);

    await stepper.increment();
    await stepper.increment();

    expect(await stepper.value()).toBe(2);
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Stepper > increments
Test Files  1 passed (1)
Tests  1 passed (1)
```

Методы harness сами дожидаются стабильности, поэтому `whenStable` в тесте не нужен.

## Блоки defer

```ts
import { Component } from '@angular/core';
import { DeferBlockBehavior, DeferBlockState, TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-page',
  template: `@defer (on viewport) { chart } @placeholder { <p>placeholder</p> } @loading { loading }`,
})
class Page {}

describe('Page', () => {
  it('renders each state on demand', async () => {
    TestBed.configureTestingModule({ deferBlockBehavior: DeferBlockBehavior.Manual });
    const fixture = TestBed.createComponent(Page);
    await fixture.whenStable();
    const text = () => (fixture.nativeElement.textContent as string).trim();
    const [block] = await fixture.getDeferBlocks();

    expect(text()).toBe('placeholder');
    await block.render(DeferBlockState.Loading);
    expect(text()).toBe('loading');
    await block.render(DeferBlockState.Complete);
    expect(text()).toBe('chart');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Page > renders each state on demand
Test Files  1 passed (1)
Tests  1 passed (1)
```

## fakeAsync без zone.js

```ts
import { fakeAsync } from '@angular/core/testing';

describe('fakeAsync', () => {
  it('needs zone.js', () => {
    expect(() => fakeAsync(() => {})()).toThrowError(/zone/i);
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > fakeAsync > needs zone.js
Test Files  1 passed (1)
Tests  1 passed (1)
```

В новом проекте без zone.js используйте таймеры Vitest.

## Справочник

| Средство | Назначение |
|---|---|
| `TestBed.configureTestingModule` | провайдеры и настройки теста |
| `TestBed.inject` | получить зависимость |
| `TestBed.createComponent(type, { bindings })` | создать компонент |
| `fixture.componentRef.setInput` | задать вход по имени |
| `fixture.whenStable` | дождаться стабильности |
| `TestBed.tick` | выполнить эффекты и проверку сейчас |
| `TestBed.overrideComponent` | заменить части компонента |
| `provideHttpClientTesting` | фиктивный HTTP |
| `RouterTestingHarness` | навигация в тесте |
| `expect.poll` | повторять проверку до успеха |
| `vi.fn`, `vi.spyOn`, `vi.useFakeTimers` | подмены и время |

| Команда | Что делает |
|---|---|
| `ng test` | запуск, в терминале — с наблюдением |
| `ng test --watch=false` | один прогон, для CI |
| `ng test --filter "^Cart"` | тесты по имени |
| `ng test --include app/cart` | тесты из пути |
| `ng test --coverage` | покрытие |
| `ng test --browsers ChromiumHeadless` | в настоящем браузере |

> ⚠️ Проверить: 

## Подвохи

- Проверка сразу после клика без `whenStable` видит старый DOM.
- Подмена в модуле не действует на `providers` компонента.
- Без `backend.verify()` лишний запрос останется незамеченным.
- jsdom не считает стили и размеры: вёрстку и видимость проверяют в браузере.
- Тест приватных методов ломается при любой переработке.
- `detectChanges()` может скрыть пропущенное уведомление: компонент обновился в тесте, но не в приложении.
- Подмена со слишком широким типом расходится с настоящим сервисом молча.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что ждёт `fixture.whenStable()`?</summary>

Проверку изменений и незавершённую работу.

→ [основы](basics.ru.md#первый-тест-компонента)

</details>

<details><summary>2. Делят ли тесты один сервис?</summary>

Нет, инжектор новый.

→ [основы](basics.ru.md#сервис)

</details>

<details><summary>3. Как задать вход при создании?</summary>

`inputBinding`.

→ [основы](basics.ru.md#входы-и-выходы)

</details>

<details><summary>4. Нужен ли `TestBed` для чистого pipe?</summary>

Нет.

→ [основы](basics.ru.md#pipe-без-testbed)

</details>

<details><summary>5. Как заменить сервис?</summary>

`{ provide, useValue }`.

→ [продвинутая](advanced.ru.md#подмена-зависимости)

</details>

<details><summary>6. Как заменить провайдер компонента?</summary>

`overrideComponent`.

→ [продвинутая](advanced.ru.md#провайдеры-компонента)

</details>

<details><summary>7. Зачем `verify()`?</summary>

Найти необработанные запросы.

→ [продвинутая](advanced.ru.md#http)

</details>

<details><summary>8. Чем управлять временем без zone.js?</summary>

Таймерами Vitest.

→ [продвинутая](advanced.ru.md#таймеры)

</details>

<details><summary>9. Что даёт harness?</summary>

Тесты не зависят от разметки.

→ [эксперт](expert.ru.md#component-harness)

</details>

<details><summary>10. Как проверить `@loading`?</summary>

`DeferBlockBehavior.Manual` и `render`.

→ [эксперт](expert.ru.md#блоки-defer)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
