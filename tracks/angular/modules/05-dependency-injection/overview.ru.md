---
title: "05 · Внедрение зависимостей"
lang: ru
track: angular
kind: module
doc: overview
slug: 05-dependency-injection
part: 1
levels: [1, 2, 3, 4]
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Внедрение зависимостей

🌐 **Русский** · [English](overview.en.md)

> Компонент не создаёт свои зависимости, а просит их: `inject(Cart)`. Где объявлен провайдер, там и определяется, сколько будет экземпляров и кто их видит.

## Коротко

Все варианты провайдеров и поиска по иерархии проверены запуском на Angular 22.3.2.

## Ключевые идеи

- `@Service()` делает сервис одним на приложение.
- `inject()` работает только в контексте внедрения.
- Провайдер у компонента создаёт отдельный экземпляр на компонент.
- `InjectionToken` — ключ для значений и интерфейсов.
- Поиск идёт вверх: сначала элементы, затем инжекторы приложения.

## Минимальный пример

```ts
import { Component, computed, inject, Service, signal } from '@angular/core';
import { render, html } from './harness';

@Service()
class Cart {
  private readonly items = signal<string[]>([]);
  readonly count = computed(() => this.items().length);

  add(item: string): void {
    this.items.update((items) => [...items, item]);
  }
}

@Component({ selector: 'app-badge', template: `<b>{{ cart.count() }}</b>` })
class Badge {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-product', template: `<button (click)="cart.add('tea')">Buy</button>` })
class Product {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-root', imports: [Badge, Product], template: `<app-badge /><app-product />` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-badge><b>0</b></app-badge><app-product><button>Buy</button></app-product>
<app-badge><b>1</b></app-badge><app-product><button>Buy</button></app-product>
```

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| Общее состояние и логика | `@Service()` |
| Экземпляр на компонент | `providers` у компонента |
| Настройка, строка, функция | `InjectionToken` |
| Замена реализации | `useClass`, `useValue` |
| Набор расширений | `multi: true` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сервисы, inject, провайдеры |
| [2. Продвинутая теория](advanced.ru.md) | токены, иерархия инжекторов, опции inject |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 05-dependency-injection level 5` |
| 6. Тесты | пока не создан — `/learn angular 05-dependency-injection level 6` |

## Связанные материалы

- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [Внедрение зависимостей как принцип](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [DI в .NET](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Angular: директивы и пайпы](../06-directives-and-pipes/overview.ru.md)
- [Angular: маршрутизация](../07-routing/overview.ru.md)
- [Angular: управление состоянием](../11-state-management/overview.ru.md)
- [Angular: тестирование](../13-testing/overview.ru.md)
- [Angular: динамические компоненты и DI](../17-dynamic-components-and-advanced-di/overview.ru.md)
- [Angular: архитектура](../19-architecture/overview.ru.md)
- Аналог в C#: [справочник DI, Options и Configuration](../../../csharp/modules/13a-di-options-configuration-catalog/overview.ru.md)
