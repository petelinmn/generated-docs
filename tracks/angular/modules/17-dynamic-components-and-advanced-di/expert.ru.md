---
title: "17 · Динамические компоненты и продвинутое DI: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 17 · Динамические компоненты и продвинутое DI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Инжектор окружения

```ts
import {
  createEnvironmentInjector, DestroyRef, EnvironmentInjector, inject, Injectable, InjectionToken,
  runInInjectionContext,
} from '@angular/core';
import { TestBed } from '@angular/core/testing';

const TENANT = new InjectionToken<string>('tenant');

@Injectable()
class Session {
  readonly tenant = inject(TENANT);
  constructor() {
    inject(DestroyRef).onDestroy(() => console.log('closed', this.tenant));
  }
}

const root = TestBed.inject(EnvironmentInjector);
const child = createEnvironmentInjector([Session, { provide: TENANT, useValue: 'acme' }], root);

runInInjectionContext(child, () => console.log('open', inject(Session).tenant));
child.destroy(); // its services are destroyed with it
```

```text
open acme
closed acme
```

## Провайдеры маршрута

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

const SECTION = new InjectionToken<string>('section', { factory: () => 'root' });

@Component({ template: `section: {{ section }}` })
class Page {
  protected readonly section = inject(SECTION);
}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'home', component: Page },
      {
        path: 'admin',
        providers: [{ provide: SECTION, useValue: 'admin' }], // for this subtree only
        children: [{ path: 'users', component: Page }],
      },
    ]),
  ],
});

const harness = await RouterTestingHarness.create();
for (const url of ['/home', '/admin/users']) {
  await harness.navigateByUrl(url);
  console.log(url, '->', harness.routeNativeElement!.textContent);
}
```

```text
/home -> section: root
/admin/users -> section: admin
```

## Связь через предка

```ts
import { Component, Directive, inject } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appTabs]' })
class Tabs {
  private next = 0;
  register(): number {
    return ++this.next;
  }
}

@Component({ selector: 'app-tab', template: `tab {{ number }};` })
class Tab {
  // The nearest ancestor with the directive; optional outside a tab group.
  private readonly tabs = inject(Tabs, { optional: true });
  protected readonly number = this.tabs?.register() ?? 'standalone';
}

@Component({
  selector: 'app-page',
  imports: [Tabs, Tab],
  template: `<div appTabs><app-tab /><app-tab /></div> <div appTabs><app-tab /></div> <app-tab />`,
})
class Page {}

console.log(html(await render(Page)));
```

```text
<div apptabs=""><app-tab>tab 1;</app-tab><app-tab>tab 2;</app-tab></div><div apptabs=""><app-tab>tab 1;</app-tab></div><app-tab>tab standalone;</app-tab>
```

## Справочник

| Средство | Где в дереве | Кто уничтожает |
|---|---|---|
| `NgComponentOutlet` | на месте в шаблоне | Angular |
| `ViewContainerRef.createComponent` | рядом с якорем | вы или контейнер |
| `createComponent` + `attachView` | где угодно | вы |
| `ViewContainerRef.createEmbeddedView` | шаблон рядом с якорем | вы или контейнер |

| Опция создания | Назначение |
|---|---|
| `bindings` | `inputBinding`, `outputBinding`, `twoWayBinding` |
| `directives` | директивы на хосте |
| `injector`, `environmentInjector` | откуда брать зависимости |
| `projectableNodes` | содержимое для `ng-content` |
| `index` | позиция в контейнере |

| Инжектор | Создаётся |
|---|---|
| элемента | для компонента или директивы с `providers` |
| окружения | приложение, маршрут с `providers`, `createEnvironmentInjector` |
| обычный `Injector.create` | вручную, чтобы передать отдельные значения |

> ⚠️ Проверить: 

## Подвохи

- Без `attachView` созданный вручную компонент не обновляется.
- Забытый `destroy` оставляет компонент и подписки в памяти.
- `ref.instance.value = x` обходит входы: используйте `bindings` или `setInput`.
- Опечатка в имени входа в `inputs` не ловится компилятором.
- Без `multi: true` второй провайдер заменяет первый.
- Динамический компонент всё равно входит в бандл, если импортирован статически.
- Инжектор элемента, где объявлен `ng-template`, а не где он вставлен, определяет его зависимости.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Как показать компонент, класс которого лежит в переменной?</summary>

`NgComponentOutlet`.

→ [основы](basics.ru.md#ngcomponentoutlet)

</details>

<details><summary>2. Как подписаться на выход созданного компонента?</summary>

`outputBinding`.

→ [основы](basics.ru.md#создание-из-кода)

</details>

<details><summary>3. Что такое `$implicit`?</summary>

Значение для `let-x` без имени.

→ [основы](basics.ru.md#шаблон-от-вызывающего)

</details>

<details><summary>4. Зачем `attachView`?</summary>

Чтобы компонент проверялся.

→ [продвинутая](advanced.ru.md#компонент-вне-дерева)

</details>

<details><summary>5. Как добавить директиву при создании?</summary>

Опцией `directives`.

→ [продвинутая](advanced.ru.md#директивы-на-созданном-компоненте)

</details>

<details><summary>6. Как дать каждому экземпляру своё значение?</summary>

Своим `Injector`.

→ [продвинутая](advanced.ru.md#свой-инжектор-для-экземпляра)

</details>

<details><summary>7. Что даёт `multi: true`?</summary>

Массив всех значений.

→ [продвинутая](advanced.ru.md#реестр-через-multi-провайдер)

</details>

<details><summary>8. Что происходит при `destroy` инжектора?</summary>

Уничтожаются его сервисы.

→ [эксперт](expert.ru.md#инжектор-окружения)

</details>

<details><summary>9. Где действуют `providers` маршрута?</summary>

В этом маршруте и его детях.

→ [эксперт](expert.ru.md#провайдеры-маршрута)

</details>

<details><summary>10. Как не падать, если предка нет?</summary>

`{ optional: true }`.

→ [эксперт](expert.ru.md#связь-через-предка)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)
- [Внедрение зависимостей в проектировании](../../../software-design/modules/07-dependency-injection/overview.ru.md)

## Источники

- [Programmatic rendering](https://angular.dev/guide/components/programmatic-rendering)
- [ng-template](https://angular.dev/guide/templates/ng-template)
- [Hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [createComponent](https://angular.dev/api/core/createComponent)
