---
title: "06 · Директивы и пайпы"
lang: ru
track: angular
kind: module
doc: overview
slug: 06-directives-and-pipes
part: 1
levels: [1, 2, 3, 4]
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Директивы и пайпы

🌐 **Русский** · [English](overview.en.md)

> Директива добавляет поведение существующему элементу, а пайп преобразует значение прямо в шаблоне. Оба позволяют вынести повторяющееся из компонентов.

## Коротко

Встроенные и собственные директивы и пайпы выполнены на Angular 22.3.2 с локалью `en-US` по умолчанию.

## Ключевые идеи

- Атрибутная директива меняет хост через `host`.
- Пайп — функция преобразования для шаблона.
- Пайпы по умолчанию чистые: реагируют на новую ссылку.
- `*x` — сокращение для `ng-template` и структурной директивы.
- `hostDirectives` компонуют поведение без наследования.

## Минимальный пример

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'truncate' })
class TruncatePipe implements PipeTransform {
  transform(value: string, max = 10): string {
    return value.length > max ? `${value.slice(0, max)}…` : value;
  }
}

@Component({
  selector: 'app-root',
  imports: [TruncatePipe],
  template: `<p>{{ title() | truncate }}</p><p>{{ title() | truncate: 3 }}</p>`,
})
class App {
  protected readonly title = signal('Dependency injection');
}

console.log(html(await render(App)));
```

```text
<p>Dependency…</p><p>Dep…</p>
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Повторяющееся поведение элемента | атрибутная директива |
| Формат даты, денег, текста | пайп |
| Своё условие показа | структурная директива |
| Шаблон строки задаёт родитель | `ng-template` и `ngTemplateOutlet` |
| Поведение внутри своего компонента | `hostDirectives` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | атрибутные директивы, встроенные пайпы |
| [2. Продвинутая теория](advanced.ru.md) | структурные директивы, hostDirectives, чистота пайпов |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 06-directives-and-pipes level 5` |
| 6. Тесты | пока не создан — `/learn angular 06-directives-and-pipes level 6` |

## Связанные материалы

- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [Строки, числа и даты в JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md)
- [Angular: стили и анимации](../14-styling-and-animations/overview.ru.md)
- [Angular: динамические компоненты и DI](../17-dynamic-components-and-advanced-di/overview.ru.md)
