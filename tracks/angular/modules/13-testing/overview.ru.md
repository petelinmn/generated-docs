---
title: "13 · Тестирование"
lang: ru
track: angular
kind: module
doc: overview
slug: 13-testing
part: 2
levels: [1, 2, 3, 4]
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# 13 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тест Angular создаёт настоящий компонент или сервис в маленьком тестовом инжекторе, действует так, как действовал бы пользователь, и проверяет то, что видно снаружи. Раннер по умолчанию — Vitest.

## Коротко

Все тесты модуля запущены командой `ng test --watch=false --reporters=verbose` в проекте, созданном Angular CLI 22.3 (Vitest 5.1, среда jsdom). Под каждым примером — строки реального вывода без времени выполнения.

## Ключевые идеи

- `TestBed` собирает инжектор для одного теста.
- `await fixture.whenStable()` ждёт обновления экрана.
- Зависимости подменяются провайдерами.
- HTTP проверяется без сети.
- Harness прячет разметку компонента.

## Минимальный пример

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

## Когда использовать и когда нет

| Что проверять | Как |
|---|---|
| чистую функцию, pipe | обычный тест без `TestBed` |
| сервис | `TestBed.inject` |
| компонент | `createComponent` и DOM |
| переиспользуемый виджет | component harness |
| маршруты и guards | `RouterTestingHarness` |
| сценарий целиком в браузере | end-to-end инструмент |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тесты компонентов и сервисов |
| [2. Продвинутая теория](advanced.ru.md) | подмены, HTTP, маршруты, harness |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 13-testing level 5` |
| 6. Тесты | пока не создан — `/learn angular 13-testing level 6` |

## Связанные материалы

- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)
- [Тестирование в React](../../../react/modules/10-testing/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
