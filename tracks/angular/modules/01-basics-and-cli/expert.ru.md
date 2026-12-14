---
title: "01 · Основы и CLI: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Основы и CLI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Конфигурации сборки

В `angular.json` у цели `build` есть конфигурации `production` (по умолчанию) и `development`; `serve` по умолчанию берёт `development`. Бюджеты нового проекта: предупреждение при начальном бандле больше 500 кБ, ошибка — больше 1 МБ; для стилей одного компонента — 4 и 8 кБ.

| Часть `angular.json` | Значение в новом проекте |
|---|---|
| `build.builder` | `@angular/build:application` |
| `serve.builder` | `@angular/build:dev-server` |
| `test.builder` | `@angular/build:unit-test` |
| `production.outputHashing` | `all` |
| `development.optimization` | `false` |

## Создание и уничтожение

```ts
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-clock',
  template: `{{ label() }}`,
})
class Clock {
  protected readonly label = signal('ready');

  constructor() {
    console.log('constructor');
    inject(DestroyRef).onDestroy(() => console.log('destroyed'));
  }

  ngOnInit(): void {
    console.log('init');
  }
}

const fixture = await render(Clock);
console.log('rendered');
fixture.destroy();
```

```text
constructor
init
rendered
destroyed
```

## Параметры ng new

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `--standalone` | `true` | без `NgModule` |
| `--strict` | `true` | строгие проверки и бюджеты |
| `--test-runner` | `vitest` | либо `karma` |
| `--file-name-style-guide` | `2025` | `app.ts` вместо `app.component.ts` |
| `--prefix` | `app` | префикс селекторов |
| `--style` | — | `css`, `scss`, `sass`, `less`, `tailwind` |
| `--ssr` | — | серверный рендеринг |
| `--skip-tests` | `false` | не создавать `.spec.ts` |
| `--minimal` | `false` | без тестового окружения |

Прочерк означает, что страница справки значения по умолчанию не называет.

## Старые проекты

До версии 19 `standalone` по умолчанию был `false`, а компоненты объявлялись в `NgModule`. В коде таких проектов встречаются `app.component.ts`, классы с суффиксом `Component`, `AppModule` и `platformBrowserDynamic().bootstrapModule(AppModule)`. Всё это продолжает работать; новый код пишут standalone-компонентами. Переходить помогают `ng update` и встроенные миграции — см. модуль 20 в [дорожной карте](../../overview.ru.md).

> ⚠️ Проверить: 

## Подвохи

- Тег без импорта компонента — ошибка компиляции, а не молчаливый пустой элемент.
- Обычное поле класса, изменённое из таймера, не обновит шаблон: используйте сигналы.
- `ng serve` — сервер разработки, не для production.
- Версии `@angular/*` должны совпадать по мажорной версии.
- Каждая версия Angular поддерживает свой диапазон Node.js и TypeScript.
- Обращение к `document` напрямую ломает серверный рендеринг.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какой порт у `ng serve` по умолчанию?</summary>

4200\.

→ [основы](basics.ru.md#создание-проекта)

</details>

<details><summary>2. Где точка входа приложения?</summary>

`src/main.ts`.

→ [основы](basics.ru.md#структура-проекта)

</details>

<details><summary>3. Что задаёт `selector`?</summary>

Имя тега компонента.

→ [основы](basics.ru.md#первый-компонент)

</details>

<details><summary>4. Что нужно, чтобы использовать компонент в шаблоне?</summary>

Добавить в `imports`.

→ [основы](basics.ru.md#компонент-внутри-компонента)

</details>

<details><summary>5. Когда обнаружится опечатка в шаблоне?</summary>

При компиляции.

→ [основы](basics.ru.md#компилятор-проверяет-шаблон)

</details>

<details><summary>6. Что принимает `bootstrapApplication`?</summary>

Корневой компонент и конфигурацию.

→ [продвинутая](advanced.ru.md#запуск-приложения)

</details>

<details><summary>7. Как посмотреть, что создаст генератор?</summary>

`--dry-run`.

→ [продвинутая](advanced.ru.md#генераторы)

</details>

<details><summary>8. Чем запускаются тесты?</summary>

Vitest через `ng test`.

→ [продвинутая](advanced.ru.md#тесты-и-сборка)

</details>

<details><summary>9. Какую конфигурацию собирает `ng build`?</summary>

`production`.

→ [эксперт](expert.ru.md#конфигурации-сборки)

</details>

<details><summary>10. С какой версии standalone по умолчанию?</summary>

С 19.

→ [эксперт](expert.ru.md#параметры-ng-new)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [Трек TypeScript](../../../typescript/modules/07-classes/overview.ru.md)
- [Трек React](../../../react/modules/01-components-and-jsx/overview.ru.md)

## Источники

- [Installation](https://angular.dev/installation)
- [ng new](https://angular.dev/cli/new)
- [File structure](https://angular.dev/reference/configs/file-structure)
- [Components](https://angular.dev/guide/components)
- [Selectors](https://angular.dev/guide/components/selectors)
- [Style guide](https://angular.dev/style-guide)
