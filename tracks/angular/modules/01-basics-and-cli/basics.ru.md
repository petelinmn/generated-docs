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
updated: 2026-12-08
---

# 01 · Основы и CLI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Создаём проект и пишем первые компоненты.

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
