---
title: "10 · RxJS в Angular"
lang: ru
track: angular
kind: module
doc: overview
slug: 10-rxjs-in-angular
part: 2
levels: [1, 2, 3, 4]
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 10 · RxJS в Angular

🌐 **Русский** · [English](overview.en.md)

> Сигналы описывают состояние, RxJS — события во времени. Пакет `@angular/core/rxjs-interop` переводит одно в другое: `toSignal`, `toObservable`, `takeUntilDestroyed`, а `resource` и `rxResource` загружают данные по сигналам.

## Коротко

Подписки, время срабатывания и отмена проверены запуском на Angular 22.3.2 и RxJS 7.8.2.

## Ключевые идеи

- `toSignal` подписывается сразу и отписывается сам.
- `toObservable` асинхронен: промежуточные значения теряются.
- `takeUntilDestroyed` заменяет `destroy$`.
- `resource` отменяет устаревшую загрузку.
- Не подписывайтесь дважды там, где хватит одного раза.

## Минимальный пример

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';
import { catchError, debounceTime, distinctUntilChanged, filter, of, switchMap } from 'rxjs';

@Component({
  selector: 'app-search',
  template: `@for (hit of results(); track hit) { <li>{{ hit }}</li> }`,
})
class Search {
  private readonly http = inject(HttpClient);
  readonly query = signal('');

  // Signal in, RxJS for time and cancellation, signal out.
  protected readonly results = toSignal(
    toObservable(this.query).pipe(
      debounceTime(20),
      distinctUntilChanged(),
      filter((q) => q.length > 1),
      switchMap((q) =>
        this.http.get<string[]>('/api/search', { params: { q } }).pipe(catchError(() => of<string[]>([]))),
      ),
    ),
    { initialValue: [] as string[] },
  );
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const fixture = TestBed.createComponent(Search);
const wait = () => new Promise((resolve) => setTimeout(resolve, 60));

for (const query of ['t', 'te', 'tea']) {
  fixture.componentInstance.query.set(query);
  TestBed.tick();
}
await wait();
const request = backend.expectOne((r) => r.url === '/api/search');
console.log(request.request.urlWithParams);
request.flush(['green tea', 'black tea']);
await fixture.whenStable();
console.log(html(fixture));
```

```text
/api/search?q=tea
<li>green tea</li><li>black tea</li>
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Показать поток в шаблоне | `toSignal` или `async` |
| Поиск с паузой и отменой | `toObservable` и RxJS |
| Загрузка по идентификатору | `httpResource`, `resource`, `rxResource` |
| Ручная подписка в компоненте | `takeUntilDestroyed` |
| Простое производное значение | `computed`, без RxJS |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | async, toSignal, takeUntilDestroyed |
| [2. Продвинутая теория](advanced.ru.md) | toObservable, resource, rxResource |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 10-rxjs-in-angular level 5` |
| 6. Тесты | пока не создан — `/learn angular 10-rxjs-in-angular level 6` |

## Связанные материалы

- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [RxJS: операторы высшего порядка](../../../rxjs/modules/06-higher-order-mapping/overview.ru.md)
- [RxJS: паттерны и подвохи](../../../rxjs/modules/12-patterns-and-pitfalls/overview.ru.md)
- [Angular: обнаружение изменений](../12-change-detection/overview.ru.md)
