---
title: "08 · HTTP"
lang: ru
track: angular
kind: module
doc: overview
slug: 08-http
part: 2
levels: [1, 2, 3, 4]
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 08 · HTTP

🌐 **Русский** · [English](overview.en.md)

> `HttpClient` возвращает `Observable`: запрос уходит при подписке и отменяется отпиской. Interceptors обрабатывают все запросы в одном месте, а `httpResource` связывает загрузку с сигналами.

## Коротко

Сеть не используется: ответы подставляет `HttpTestingController`. Примеры выполнены на Angular 22.3.2.

## Ключевые идеи

- Без подписки запроса нет; две подписки — два запроса.
- Тип ответа не проверяется во время выполнения.
- Ошибки — `HttpErrorResponse`, сбой сети — статус 0.
- Interceptor клонирует запрос, а не меняет его.
- `httpResource` — для чтения, не для записи.

## Минимальный пример

```ts
import { HttpClient, HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { tap } from 'rxjs';

const TOKEN = new InjectionToken<string>('token', { factory: () => 'secret-from-session' });

const auth: HttpInterceptorFn = (request, next) => {
  // Requests are immutable: clone to change.
  const token = inject(TOKEN);
  const own = request.url.startsWith('/api/');
  return next(own ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : request);
};

const logging: HttpInterceptorFn = (request, next) => {
  console.log('->', request.url, request.headers.has('Authorization') ? 'with token' : 'no token');
  return next(request).pipe(tap({ complete: () => console.log('<-', request.url) }));
};

TestBed.configureTestingModule({
  providers: [provideHttpClient(withInterceptors([auth, logging])), provideHttpClientTesting()],
});
const backend = TestBed.inject(HttpTestingController);
const http = TestBed.inject(HttpClient);

http.get('/api/me').subscribe();
backend.expectOne('/api/me').flush({});

http.get('https://other.example/data').subscribe();
backend.expectOne('https://other.example/data').flush({});
```

```text
-> /api/me with token
<- /api/me
-> https://other.example/data no token
<- https://other.example/data
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Чтение данных по сигналам | `httpResource` |
| Создание, изменение, удаление | `HttpClient` |
| Токен, логирование, общие ошибки | interceptor |
| Комбинации, повторы, отмена | `HttpClient` и RxJS |
| Тест без сети | `HttpTestingController` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | HttpClient, запросы и ошибки |
| [2. Продвинутая теория](advanced.ru.md) | interceptors, httpResource, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 08-http level 5` |
| 6. Тесты | пока не создан — `/learn angular 08-http level 6` |

## Связанные материалы

- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [RxJS: обработка ошибок](../../../rxjs/modules/08-error-handling/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Angular: формы](../09-forms/overview.ru.md)
- [Angular: RxJS в Angular](../10-rxjs-in-angular/overview.ru.md)
- [Angular: тестирование](../13-testing/overview.ru.md)
- [Angular: SSR и гидратация](../16-ssr-and-hydration/overview.ru.md)
- [Angular: безопасность](../18-security/overview.ru.md)
