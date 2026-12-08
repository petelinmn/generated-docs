---
title: "16 · SSR и гидратация: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# 16 · SSR и гидратация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Инкрементальная гидратация

```ts
import { Component } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-reviews', template: `<p>reviews</p>` })
class Reviews {}

@Component({
  selector: 'app-root',
  imports: [Reviews],
  template: `
    @defer (on idle) { <app-reviews /> } @placeholder { <span>plain defer</span> }
    @defer (on idle; hydrate on interaction) { <app-reviews /> } @placeholder { <span>hydrate trigger</span> }
  `,
})
class App {}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration()] }, context);

const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
const body = page.match(/<app-root[^>]*>(.*)<\/app-root>/)![1];
console.log(body.replace(/<!--[^>]*-->/g, '').replace(/ (ngh|ngb|jsaction)="[^"]*"/g, ''));
```

```text
Angular is running in development mode.
<span>plain defer</span><app-reviews><p>reviews</p></app-reviews>
```

Обычный `@defer` отдаёт с сервера заглушку, блок с `hydrate` — содержимое. Его код загрузится и подключится по триггеру.

| Триггер | Когда гидратировать |
|---|---|
| `hydrate on idle`, `immediate`, `timer(…)` | по времени |
| `hydrate on viewport`, `hover`, `interaction` | по действию пользователя |
| `hydrate when условие` | по условию |
| `hydrate never` | никогда: статичный HTML |

Включена по умолчанию с `provideClientHydration()` вместе с повтором событий; отключается `withNoIncrementalHydration()`.

> ⚠️ Проверить: 

## Проверка заголовка Host

Без разрешённого имени хоста сервер отвечает 400:

```text
ERROR: Bad Request ("http://localhost:4000/about").
Header "host" with value "localhost:4000" is not allowed.
```

Это защита от подмены адреса запроса (SSRF). Имена задают переменной `NG_ALLOWED_HOSTS` или в `angular.json` (`security.allowedHosts`, в новом проекте список пуст).

> ⚠️ Проверить: 

## Справочник

| Средство | Назначение |
|---|---|
| `RenderMode.Server`, `Prerender`, `Client` | режим маршрута |
| `getPrerenderParams` | значения параметров при сборке |
| `fallback` | что делать с непререндеренным: сервер (по умолчанию), клиент, ничего |
| `status`, `headers` в `ServerRoute` | статус и заголовки |
| `REQUEST`, `RESPONSE_INIT`, `REQUEST_CONTEXT` | запрос и ответ; в браузере и при сборке `null` |
| `ngSkipHydration` | перерисовать компонент вместо гидратации |
| `PendingTasks` | дождаться асинхронной работы перед отправкой |
| `"outputMode": "static"` | только статические файлы, без сервера |

> ⚠️ Проверить: 

## Подвохи

- Прямые операции с DOM (`appendChild`, `innerHTML`) ломают гидратацию.
- Неверный HTML (`div` внутри `p`, таблица без `tbody`) браузер перестроит, и деревья разойдутся.
- Разный вывод на сервере и клиенте (дата, случайное число, проверка платформы в шаблоне) даёт скачок или ошибку.
- Переменная уровня модуля на сервере общая для всех запросов.
- Таймер, который не заканчивается, не даёт приложению стать стабильным.
- Кеш передачи кладёт данные прямо в HTML: не расширяйте его на личные ответы без необходимости.
- Пререндеренная страница показывает данные на момент сборки.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что нужно клиенту помимо HTML?</summary>

Разметка гидратации и `ng-state`.

→ [основы](basics.ru.md#что-возвращает-сервер)

</details>

<details><summary>2. Какой режим для личного кабинета?</summary>

`Client`.

→ [основы](basics.ru.md#режимы-по-маршрутам)

</details>

<details><summary>3. Что будет с непререндеренным параметром?</summary>

По умолчанию отрисуется на сервере.

→ [основы](basics.ru.md#что-получается)

</details>

<details><summary>4. Что делает гидратация с DOM?</summary>

Переиспользует.

→ [продвинутая](advanced.ru.md#гидратация-сохраняет-dom)

</details>

<details><summary>5. Какая ошибка при расхождении?</summary>

NG0500 и родственные.

→ [продвинутая](advanced.ru.md#расхождение)

</details>

<details><summary>6. Где обращаться к `window`?</summary>

В `afterNextRender`.

→ [продвинутая](advanced.ru.md#браузерные-api)

</details>

<details><summary>7. Кешируется ли запрос с `Authorization`?</summary>

Нет по умолчанию.

→ [продвинутая](advanced.ru.md#кеш-http-ответов)

</details>

<details><summary>8. Что отдаёт сервер для блока с `hydrate`?</summary>

Содержимое.

→ [эксперт](expert.ru.md#инкрементальная-гидратация)

</details>

<details><summary>9. Почему сервер отвечает 400?</summary>

Хост не разрешён.

→ [эксперт](expert.ru.md#проверка-заголовка-host)

</details>

<details><summary>10. Чему равен `REQUEST` в браузере?</summary>

`null`.

→ [эксперт](expert.ru.md#справочник)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Серверный рендеринг в React](../../../react/modules/14-server-rendering/overview.ru.md)

## Источники

- [Server-side rendering](https://angular.dev/guide/ssr)
- [Hydration](https://angular.dev/guide/hydration)
- [Incremental hydration](https://angular.dev/guide/incremental-hydration)
- [Preventing SSRF](https://angular.dev/best-practices/security#preventing-server-side-request-forgery-ssrf)
