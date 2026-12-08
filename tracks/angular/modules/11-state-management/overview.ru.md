---
title: "11 · Управление состоянием"
lang: ru
track: angular
kind: module
doc: overview
slug: 11-state-management
part: 2
levels: [1, 2, 3, 4]
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · Управление состоянием

🌐 **Русский** · [English](overview.en.md)

> Состояние стоит держать как можно ближе к тому, кто им пользуется: в компоненте, затем в сервисе, и только потом в специализированной библиотеке. NgRx SignalStore даёт для этого готовую структуру поверх сигналов.

## Коротко

Примеры выполнены на Angular 22.3.2 и `@ngrx/signals` 22.0.1.

## Ключевые идеи

- Начинайте с сигнала в компоненте.
- Общее состояние — в сервисе с методами.
- Производные значения вычисляйте, а не храните.
- SignalStore собирается из функций `with…`.
- Изменять состояние извне стора нельзя по умолчанию.

## Минимальный пример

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

## Когда использовать и когда нет

| Состояние | Где хранить |
|---|---|
| Открыта ли панель, номер вкладки | в компоненте |
| Корзина, пользователь | сервис |
| Фильтры и страница, которыми делятся ссылкой | URL |
| Данные сервера | `httpResource` или стор |
| Много похожих сторов, сущности, общие приёмы | NgRx SignalStore |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | состояние в компоненте и сервисе |
| [2. Продвинутая теория](advanced.ru.md) | NgRx SignalStore, сущности, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 11-state-management level 5` |
| 6. Тесты | пока не создан — `/learn angular 11-state-management level 6` |

## Связанные материалы

- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [Контекст и редьюсеры в React](../../../react/modules/08-context-and-reducers/overview.ru.md)
- [Angular: архитектура](../19-architecture/overview.ru.md)
