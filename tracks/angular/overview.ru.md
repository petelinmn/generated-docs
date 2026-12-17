---
title: "Angular"
lang: ru
track: angular
kind: track
doc: overview
slug: angular
tags: [angular, typescript, components, signals, spa]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
default_level: 4
status: draft
updated: 2026-12-07
---

# Angular

🌐 **Русский** · [English](overview.en.md)

## Коротко

Angular — фреймворк для веб-приложений на TypeScript. В нём из коробки есть компоненты и шаблоны, реактивность на сигналах (signals), внедрение зависимостей, маршрутизация, формы, HTTP-клиент, серверный рендеринг и инструменты сборки и тестирования. Он силён в больших приложениях с долгой жизнью, где важны единые правила; для маленького виджета это избыточно.

**Пререквизиты:** [TypeScript](../typescript/overview.ru.md), HTML и CSS. Для модулей про потоки — [RxJS](../rxjs/overview.ru.md). Сравнить подходы можно с [React](../react/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Node.js | `^22.22.3 \|\| ^24.15.0 \|\| ^26.0.0` |
| TypeScript | 6.0 |
| Новый проект | `npx @angular/cli@22 new my-app`, затем `npm start` |
| Тесты | Vitest через `ng test` |
| Код модуля | уровни 1–4 без `code/`: примеры внутри документов |

> Материалы относятся к Angular 22: компоненты standalone, изменения отслеживаются без Zone.js (zoneless), а стратегия по умолчанию — OnPush. В старых проектах поведение может отличаться.

### Как проверялись примеры

Каждый пример — самостоятельный модуль: он скомпилирован `ngc` с `strictTemplates` и запущен в Node.js с DOM из `jsdom`, вывод в тексте настоящий. Это не браузер: раскладка, стили и анимации так не проверяются. Примеры используют небольшой вспомогательный файл `harness.ts`:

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

Чтобы повторить пример в проекте Angular CLI, положите `harness.ts` рядом и перенесите код в файл `*.spec.ts`.

## Дорожная карта

Прогресс изучения ведётся в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы и CLI](modules/01-basics-and-cli/overview.ru.md) — структура проекта, standalone-компоненты, запуск приложения
- [02 · Шаблоны](modules/02-templates/overview.ru.md) — привязки, события, `@if`, `@for`, `@switch`, переменные шаблона
- [03 · Сигналы](modules/03-signals/overview.ru.md) — `signal`, `computed`, `effect`, `linkedSignal`
- [04 · Взаимодействие компонентов](modules/04-component-interaction/overview.ru.md) — `input`, `output`, `model`, проекция контента, запросы, жизненный цикл
- [05 · Внедрение зависимостей](modules/05-dependency-injection/overview.ru.md) — сервисы, `inject`, провайдеры, токены, иерархия инжекторов
- [06 · Директивы и пайпы](modules/06-directives-and-pipes/overview.ru.md) — атрибутные и структурные директивы, `host`, встроенные и свои пайпы
- [07 · Маршрутизация](modules/07-routing/overview.ru.md) — маршруты, параметры, guards, resolvers, ленивая загрузка

### Часть 2. Продвинутые темы

- [08 · HTTP](modules/08-http/overview.ru.md) — `HttpClient`, интерсепторы, `httpResource`, тестирование запросов
- [09 · Формы](modules/09-forms/overview.ru.md) — реактивные и шаблонные формы, Signal Forms, валидация
- [10 · RxJS в Angular](modules/10-rxjs-in-angular/overview.ru.md) — `async`, `toSignal`, `toObservable`, `takeUntilDestroyed`, `resource`
- [11 · Управление состоянием](modules/11-state-management/overview.ru.md) — сервисы с сигналами, NgRx SignalStore, где хранить состояние
- [12 · Обнаружение изменений](modules/12-change-detection/overview.ru.md) — zoneless, OnPush по умолчанию, когда обновляется шаблон
- [13 · Тестирование](modules/13-testing/overview.ru.md) — `TestBed`, Vitest, подмены зависимостей, component harness
- [14 · Стили и анимации](modules/14-styling-and-animations/overview.ru.md) — инкапсуляция стилей, `host`, привязки классов, `animate.enter` и `animate.leave`

### Часть 3. Темы для опытных

- [15 · Производительность](modules/15-performance/overview.ru.md) — `@defer`, ленивые маршруты, `track`, размер сборки, профилирование
- [16 · SSR и гидрация](modules/16-ssr-and-hydration/overview.ru.md) — серверный рендеринг, гидрация, режимы маршрутов
- [17 · Динамические компоненты и сложный DI](modules/17-dynamic-components-and-advanced-di/overview.ru.md) — `createComponent`, `ng-template`, multi-провайдеры, модификаторы `inject`
- [18 · Безопасность](modules/18-security/overview.ru.md) — XSS и очистка, доверенные значения, CSRF, CSP
- [19 · Архитектура](modules/19-architecture/overview.ru.md) — структура по функциям, библиотеки, границы, большие приложения
- [20 · Устройство и миграции](modules/20-internals-and-migration/overview.ru.md) — компилятор, инструкции Ivy, `ng update`, переход на новые API

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [RxJS](../rxjs/overview.ru.md) — потоки, на которых построены `HttpClient`, формы и роутер
- [TypeScript](../typescript/overview.ru.md) — язык фреймворка
- [React](../react/overview.ru.md) — другой подход к тем же задачам
- [JavaScript](../javascript/overview.ru.md) — то, во что всё компилируется
- [C#](../csharp/overview.ru.md) — частый бэкенд для Angular-приложений
- [Blazor](../blazor/overview.ru.md) — компонентный фреймворк для .NET

## Источники

- [Angular documentation](https://angular.dev/overview)
- [Версии и совместимость](https://angular.dev/reference/versions)
- [Roadmap](https://angular.dev/roadmap)
- [CHANGELOG](https://github.com/angular/angular/blob/main/CHANGELOG.md)
