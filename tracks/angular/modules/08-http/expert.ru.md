---
title: "08 · HTTP: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 08 · HTTP: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## httpResource

```ts
import { httpResource, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApplicationRef, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type User = { name: string };

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const settle = () => TestBed.inject(ApplicationRef).whenStable();

const id = signal(1);
const user = TestBed.runInInjectionContext(() => httpResource<User>(() => `/api/users/${id()}`));

TestBed.tick(); // the request starts without any subscription
console.log(user.status(), user.isLoading(), user.value());
backend.expectOne('/api/users/1').flush({ name: 'Ann' });
await settle();
console.log(user.status(), user.value()?.name);

id.set(2);
TestBed.tick();
console.log(user.status(), user.value());
backend.expectOne('/api/users/2').flush('gone', { status: 410, statusText: 'Gone' });
await settle();
console.log(user.status(), user.hasValue(), (user.error() as { status?: number }).status);
```

```text
loading true undefined
resolved Ann
loading undefined
error false 410
```

## Ресурс в компоненте

```ts
import { httpResource, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Component({
  selector: 'app-search',
  template: `
    @if (results.isLoading()) {
      <p>Loading…</p>
    } @else if (results.error()) {
      <p>Failed</p>
    } @else if (results.hasValue()) {
      <p>{{ results.value().length }} results</p>
    }
  `,
})
class Search {
  readonly query = signal('');
  // Returning undefined means: do not send anything.
  protected readonly results = httpResource<string[]>(() =>
    this.query() ? { url: '/api/search', params: { q: this.query() } } : undefined,
  );
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const fixture = TestBed.createComponent(Search);
TestBed.tick();
console.log(`[${html(fixture)}]`);

fixture.componentInstance.query.set('te');
TestBed.tick();
const first = backend.expectOne('/api/search?q=te');
console.log(html(fixture));

fixture.componentInstance.query.set('tea');
TestBed.tick();
console.log('first cancelled:', first.cancelled);
backend.expectOne('/api/search?q=tea').flush(['green', 'black']);
await fixture.whenStable();
console.log(html(fixture));
```

```text
[]
<p>Loading…</p>
first cancelled: true
<p>2 results</p>
```

Смена параметра отменила незавершённый запрос — как `switchMap`.

## XSRF

Защита от XSRF включена по умолчанию: клиент читает cookie `XSRF-TOKEN` и добавляет заголовок `X-XSRF-TOKEN` к изменяющим запросам на свой источник (не к `GET` и `HEAD`). Это только половина защиты: сервер должен выставлять cookie и проверять заголовок. Имена меняют через `withXsrfConfiguration`.

> ⚠️ Проверить: 

## Справочник

| Настройка `provideHttpClient` | Назначение |
|---|---|
| `withInterceptors([...])` | функциональные interceptors |
| `withInterceptorsFromDi()` | классовые interceptors из DI |
| `withXhr()` | `XMLHttpRequest` вместо `fetch` |
| `withXsrfConfiguration`, `withNoXsrfProtection` | XSRF |
| `withRequestsMadeViaParent()` | передать запросы родительскому клиенту |

| Параметр запроса | Значения |
|---|---|
| `observe` | `body` (по умолчанию), `response`, `events` |
| `responseType` | `json` (по умолчанию), `text`, `blob`, `arraybuffer` |
| `params`, `headers` | неизменяемые объекты или литералы |
| `context` | `HttpContext` |
| `timeout` | миллисекунды |

| Сигнал `httpResource` | Смысл |
|---|---|
| `value`, `hasValue` | данные |
| `status`, `isLoading`, `error` | состояние |
| `reload()` | запросить снова |

Загрузить прогресс отправки файла `fetch` не умеет: для этого нужен `withXhr()`, который документация помечает устаревающим для серверного рендеринга.

> ⚠️ Проверить: 

## Подвохи

- Вызов метода без `subscribe` ничего не отправляет.
- `async`-пайп и ручная подписка на один `Observable` дают два запроса.
- `params.set(...)` без присваивания результата ничего не меняет.
- `get<User>` не гарантирует, что пришёл `User`.
- Чтение `value()` ресурса в состоянии ошибки бросает исключение: проверяйте `hasValue()`.
- `provideHttpClientTesting()` ставят после `provideHttpClient()`.
- Interceptor выполняется заново при каждом повторе: он должен быть идемпотентным.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Когда уходит запрос `HttpClient`?</summary>

При подписке.

→ [основы](basics.ru.md#первый-запрос)

</details>

<details><summary>2. Что делает отписка?</summary>

Отменяет запрос.

→ [основы](basics.ru.md#каждая-подписка--запрос)

</details>

<details><summary>3. Какой статус при сбое сети?</summary>

0\.

→ [основы](basics.ru.md#ошибки)

</details>

<details><summary>4. Проверяет ли `get<T>` форму ответа?</summary>

Нет.

→ [основы](basics.ru.md#тип-не-проверяется)

</details>

<details><summary>5. Как изменить запрос в interceptor?</summary>

`clone`.

→ [продвинутая](advanced.ru.md#interceptor)

</details>

<details><summary>6. В каком порядке идёт ответ?</summary>

В обратном.

→ [продвинутая](advanced.ru.md#порядок-и-подмена-ответа)

</details>

<details><summary>7. Как передать флаг interceptor-у?</summary>

`HttpContextToken`.

→ [продвинутая](advanced.ru.md#контекст-запроса)

</details>

<details><summary>8. Нужна ли подписка `httpResource`?</summary>

Нет.

→ [эксперт](expert.ru.md#httpresource)

</details>

<details><summary>9. Как не отправлять запрос?</summary>

Вернуть `undefined`.

→ [эксперт](expert.ru.md#ресурс-в-компоненте)

</details>

<details><summary>10. Достаточно ли клиента для защиты от XSRF?</summary>

Нет, нужен сервер.

→ [эксперт](expert.ru.md#xsrf)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [RxJS: обработка ошибок](../../../rxjs/modules/08-error-handling/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Setup](https://angular.dev/guide/http/setup)
- [Making requests](https://angular.dev/guide/http/making-requests)
- [Interceptors](https://angular.dev/guide/http/interceptors)
- [httpResource](https://angular.dev/guide/http/http-resource)
- [Testing](https://angular.dev/guide/http/testing)
- [Security](https://angular.dev/best-practices/security)
