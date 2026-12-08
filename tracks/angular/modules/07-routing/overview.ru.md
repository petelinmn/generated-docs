---
title: "07 · Маршрутизация"
lang: ru
track: angular
kind: module
doc: overview
slug: 07-routing
part: 1
levels: [1, 2, 3, 4]
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Маршрутизация

🌐 **Русский** · [English](overview.en.md)

> Маршрутизатор сопоставляет URL со списком маршрутов и показывает нужный компонент в `<router-outlet>`. Guards решают, можно ли перейти, resolvers готовят данные, а ленивые маршруты загружают код по требованию.

## Коротко

Переходы выполнены через `RouterTestingHarness` на Angular 22.3.2.

## Ключевые идеи

- Побеждает первый подходящий маршрут.
- Параметры можно получать прямо во входы компонента.
- Guard возвращает `true`, `false` или адрес перенаправления.
- `loadComponent` и `loadChildren` откладывают загрузку кода.
- Guards не заменяют проверку прав на сервере.

## Минимальный пример

```ts
import { Component, computed, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-user', template: `{{ label() }}` })
class User {
  readonly id = input.required<string>(); // path parameter
  readonly tab = input<string>(); // query parameter
  protected readonly label = computed(() => `user ${this.id()}, tab ${this.tab() ?? 'main'}`);

  constructor() {
    console.log('User created');
  }
}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: 'users/:id', component: User }], withComponentInputBinding())],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/users/1', '/users/2?tab=orders']) {
  await harness.navigateByUrl(url);
  console.log(harness.routeNativeElement!.textContent);
}
```

```text
User created
user 1, tab main
user 2, tab orders
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Страницы приложения | `Routes` и `router-outlet` |
| Адрес записи | параметр `:id` |
| Фильтры, страница, вкладка | query-параметры |
| Закрытый раздел | `canActivate` или `canMatch` |
| Несохранённая форма | `canDeactivate` |
| Редко посещаемый раздел | ленивая загрузка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, параметры, ссылки |
| [2. Продвинутая теория](advanced.ru.md) | guards, resolvers, lazy loading |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 07-routing level 5` |
| 6. Тесты | пока не создан — `/learn angular 07-routing level 6` |

## Связанные материалы

- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [RxJS: операторы высшего порядка](../../../rxjs/modules/06-higher-order-mapping/overview.ru.md)
- [Angular: HTTP](../08-http/overview.ru.md)
- [Angular: управление состоянием](../11-state-management/overview.ru.md)
- [Angular: производительность](../15-performance/overview.ru.md)
- [Angular: SSR и гидратация](../16-ssr-and-hydration/overview.ru.md)
