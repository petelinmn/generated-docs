---
title: "01 · Основы и CLI: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 01 · Основы и CLI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Модуль открывает трек: он отвечает на вопрос, из чего состоит приложение на Angular и как его создать. К концу модуля читатель умеет:

- создать проект командой `ng new` и найти в нём точку входа, корневой компонент и настройки;
- написать компонент с шаблоном, состоянием на сигнале и обработчиком события;
- вложить один компонент в другой и прочитать ошибку компилятора шаблонов.

Предыдущих модулей нет; для чтения кода нужны основы [TypeScript](../../../typescript/overview.ru.md): классы и декораторы.

## Модель: конструктор из деталей

Приложение Angular собирается как из кубиков: **компонент** (component) — это деталь с тремя частями: класс с состоянием, шаблон разметки и селектор — имя тега, которым деталь вставляют в другие. Корневой компонент `App` стоит в `index.html` как `<app-root>`, а `main.ts` запускает его вызовом `bootstrapApplication`. **Сигнал** (signal) — значение, которое сообщает шаблону, что оно изменилось; подробно — в [модуле 03](../03-signals/basics.ru.md). **Компилятор шаблонов** проверяет разметку до запуска: опечатка в имени свойства или забытый импорт — это ошибка сборки, а не пустая страница.

```mermaid
flowchart TD
  M["main.ts: bootstrapApplication(App)"] --> A["App (app-root)"]
  A --> C["OrderCard (app-order-card)"]
  C --> B["OrderBadge (app-order-badge)"]
  I["index.html: &lt;app-root&gt;"] -.-> A
```

## Создание проекта

```bash
npx @angular/cli@22 new my-app
cd my-app
npm start          # ng serve, http://localhost:4200
```

Глобальная установка (`npm install -g @angular/cli`) даёт команду `ng` без `npx`. Ниже — то, что CLI 22.3.0 записал в `package.json` при `ng new my-app --defaults`:

`package.json`:

```json
{
  "name": "my-app",
  "version": "0.0.0",
  "scripts": {
    "ng": "ng",
    "start": "ng serve",
    "build": "ng build",
    "watch": "ng build --watch --configuration development",
    "test": "ng test"
  },
  "private": true,
  "packageManager": "npm@11.12.1",
  "dependencies": {
    "@angular/common": "^22.3.0",
    "@angular/compiler": "^22.3.0",
    "@angular/core": "^22.3.0",
    "@angular/forms": "^22.3.0",
    "@angular/platform-browser": "^22.3.0",
    "@angular/router": "^22.3.0",
    "rxjs": "~7.8.0",
    "tslib": "^2.3.0"
  },
  "devDependencies": {
    "@angular/build": "^22.3.0",
    "@angular/cli": "^22.3.0",
    "@angular/compiler-cli": "^22.3.0",
    "jsdom": "^31.0.0",
    "prettier": "^3.8.1",
    "typescript": "~6.0.2",
    "vitest": "^5.0.0"
  }
}
```

## Структура проекта

| Путь | Что это |
|---|---|
| `src/main.ts` | точка входа |
| `src/index.html` | единственная HTML-страница |
| `src/styles.css` | глобальные стили |
| `src/app/app.ts`, `.html`, `.css` | корневой компонент |
| `src/app/app.config.ts` | провайдеры приложения |
| `src/app/app.routes.ts` | маршруты |
| `src/app/app.spec.ts` | тесты |
| `public/` | статические файлы, копируются как есть |
| `angular.json` | настройки сборки, запуска и тестов |

`src/main.ts`:

```ts
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
```

`src/index.html`:

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>MyApp</title>
  <base href="/">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <link rel="icon" type="image/x-icon" href="favicon.ico">
</head>
<body>
  <app-root></app-root>
</body>
</html>
```

`src/app/app.ts`:

```ts
import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('my-app');
}
```

## Первый компонент

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-hello',
  template: `
    <h1>Hello, {{ name() }}!</h1>
    <button (click)="rename()">Rename</button>
  `,
})
class Hello {
  protected readonly name = signal('Angular');

  protected rename(): void {
    this.name.set('world');
  }
}

const fixture = await render(Hello);
console.log(html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<h1>Hello, Angular!</h1><button>Rename</button>
<h1>Hello, world!</h1><button>Rename</button>
```

`selector` — имя тега, `template` — разметка, `{{ }}` — вывод значения, `(click)` — обработчик события.

## Компонент внутри компонента

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-badge',
  template: `<span class="badge">new</span>`,
})
class Badge {}

@Component({
  selector: 'app-card',
  imports: [Badge], // whatever the template uses must be imported
  template: `<article>Release <app-badge /></article>`,
})
class Card {}

console.log(html(await render(Card)));
```

```text
<article>Release <app-badge><span class="badge">new</span></app-badge></article>
```

## Компилятор проверяет шаблон

Забытый импорт:

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-card',
  template: `<app-badge />`,
})
export class Card {}
```

```text
main.ts:5:14 - error NG8001: 'app-badge' is not a known element:
1. If 'app-badge' is an Angular component, then verify that it is included in the '@Component.imports' of this component.
2. If 'app-badge' is a Web Component then add 'CUSTOM_ELEMENTS_SCHEMA' to the '@Component.schemas' of this component to suppress this message. Find more at https://next.angular.dev/errors/NG8001

5   template: `<app-badge />`,
               ~~~~~~~~~~~~~
```

Опечатка в имени поля:

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-user',
  template: `<p>{{ user().nmae }}</p>`,
})
export class User {
  protected readonly user = signal({ name: 'Ann' });
}
```

```text
main.ts:5:27 - error TS2339: Property 'nmae' does not exist on type '{ name: string; }'.

5   template: `<p>{{ user().nmae }}</p>`,
                            ~~~~
```

## Подготовка и сквозной пример

Сквозной пример трека — заказы интернет-магазина. Примеры запускаются в Node.js: компиляция `ngc` со `strictTemplates` и DOM из `jsdom`. Общий помощник — файл `harness.ts`, он целиком показан ниже: `render` создаёт компонент и ждёт стабилизации, `html` возвращает разметку без служебных комментариев Angular.

`harness.ts`:

```ts
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';

export async function render<T>(component: Type<T>): Promise<ComponentFixture<T>> {
  const fixture = TestBed.createComponent(component);
  await fixture.whenStable(); // waits for change detection and pending work
  return fixture;
}

// The rendered DOM without Angular's comments and style-scoping attributes.
export function html(fixture: ComponentFixture<unknown>): string {
  return (fixture.nativeElement as HTMLElement).innerHTML
    .replace(/<!--[\s\S]*?-->/g, '')
    .replace(/ _ng(content|host)-[\w-]+(="")?/g, '');
}
```

Чтобы повторить пример в проекте Angular CLI, `harness.ts` кладут рядом, а код переносят в файл `*.spec.ts`.

## Сценарий: карточка заказа

Карточка заказа состоит из двух компонентов: `OrderBadge` показывает метку «paid», а `OrderCard` выводит номер, количество позиций, сумму и кнопку. Родитель подключает потомка через `imports`.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-order-badge',
  template: `<span class="badge">paid</span>`,
})
class OrderBadge {}

@Component({
  selector: 'app-order-card',
  imports: [OrderBadge],
  template: `
    <article>
      <h2>Order #{{ id }}</h2>
      <p>{{ items() }} items, {{ total() }} $</p>
      <button (click)="addItem()">Add item</button>
      <app-order-badge />
    </article>
  `,
})
class OrderCard {
  protected readonly id = 1042;
  protected readonly items = signal(2);

  protected total(): number {
    return this.items() * 25;
  }

  protected addItem(): void {
    this.items.update((n) => n + 1);
  }
}

const fixture = await render(OrderCard);
console.log(html(fixture).replace(/\s+/g, ' ').trim());

const button = (fixture.nativeElement as HTMLElement).querySelector('button')!;
button.click();
button.click();
await fixture.whenStable();
console.log(html(fixture).replace(/\s+/g, ' ').trim());

```

```text
<article><h2>Order #1042</h2><p>2 items, 50 $</p><button>Add item</button><app-order-badge><span class="badge">paid</span></app-order-badge></article>
<article><h2>Order #1042</h2><p>4 items, 100 $</p><button>Add item</button><app-order-badge><span class="badge">paid</span></app-order-badge></article>
```

### Разбор

- В первой строке `{{ id }}` напечатало `1042`, а `{{ items() }}` вызвало сигнал и дало `2`: в шаблоне сигнал читают как функцию.
- `total()` посчитал `2 * 25 = 50`; `<app-order-badge>` заменён разметкой потомка, потому что `OrderBadge` указан в `imports`.
- Два нажатия вызвали `addItem()` дважды; сигнал стал `4`, и вторая строка показывает `4 items, 100 $`: шаблон обновился сам, без ручной перерисовки.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| большое приложение с кабинетом, формами и маршрутами | Angular: встроенные маршрутизатор, формы, DI, тесты | — |
| команда из десятков разработчиков, единые правила | Angular: единая структура и `ng`-генераторы | свободная сборка из библиотек |
| виджет на сайте или статичная страница | веб-компоненты, обычный JavaScript | Angular, слишком тяжёл |
| приложение на .NET с одним языком на обеих сторонах | [Blazor](../../../blazor/overview.ru.md) | Angular |

Сравнение с аналогами: [React](../../../react/overview.ru.md) — библиотека: маршруты, формы и состояние выбирают отдельно, а Angular поставляет их вместе; шаблоны Angular — отдельный язык разметки, в React разметка — JSX внутри кода. [Blazor](../../../blazor/overview.ru.md) пишут на C# и запускают на WebAssembly или сервере, Angular — на TypeScript. Сравнение подходов — в [обзоре трека](../../overview.ru.md).

## Попробуйте сами

1. Что произойдёт, если убрать `OrderBadge` из `imports` у `OrderCard`?
2. Что покажет вторая строка вывода, если нажать кнопку три раза?
3. Где в проекте указано, какой компонент запускается первым?

<details>
<summary>Ответы</summary>

1. Сборка завершится ошибкой `NG8001: 'app-order-badge' is not a known element` (подобный текст показан выше для `app-badge`): шаблон проверяется до запуска.
2. `5 items, 125 $`: каждое нажатие добавляет позицию, а `total()` пересчитывается при чтении сигнала.
3. В `src/main.ts`: `bootstrapApplication(App, appConfig)`; на странице ему соответствует `<app-root>` в `index.html`.

</details>

## Итоги

- Компонент — класс, шаблон и селектор; шаблон выводит значения через `{{ }}` и слушает события через `(click)`.
- Приложение запускает `bootstrapApplication` из `main.ts`; корень стоит в `index.html` как `<app-root>`.
- Потомка подключают в `imports` компонента-родителя; иначе компилятор сообщает `NG8001`.
- Компилятор шаблонов находит опечатки в свойствах и типах ещё на сборке.
- Проект создаёт `ng new`; `npm start` запускает сервер разработки.

**Дальше:** шаблоны выводят не только значения, но и условия и списки. Как работают привязки, `@if` и `@for`, рассказывает [модуль 02](../02-templates/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Трек TypeScript](../../../typescript/modules/07-classes/overview.ru.md)
- [Трек React](../../../react/modules/01-components-and-jsx/overview.ru.md)

## Источники

- [Installation](https://angular.dev/installation)
- [ng new](https://angular.dev/cli/new)
- [File structure](https://angular.dev/reference/configs/file-structure)
- [Components](https://angular.dev/guide/components)
- [Selectors](https://angular.dev/guide/components/selectors)
- [Style guide](https://angular.dev/style-guide)
