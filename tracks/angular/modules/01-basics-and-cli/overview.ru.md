---
title: "01 · Основы и CLI"
lang: ru
track: angular
kind: module
doc: overview
slug: 01-basics-and-cli
part: 1
levels: [1, 2, 3, 4]
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Основы и CLI

🌐 **Русский** · [English](overview.en.md)

> Angular-приложение — это дерево компонентов. Компонент — класс с декоратором `@Component`: шаблон описывает, что показать, а класс хранит состояние и обработчики. Проект создаёт и собирает Angular CLI.

## Коротко

Файлы проекта, вывод генераторов, сборка и тесты получены от настоящего Angular CLI 22.3.0; примеры компонентов выполнены в jsdom.

## Ключевые идеи

- Приложение запускается `bootstrapApplication` с корневым компонентом.
- Компоненты standalone: зависимости шаблона перечисляются в `imports`.
- Состояние для шаблона удобно держать в сигналах.
- Компилятор проверяет шаблоны.
- CLI создаёт, запускает, тестирует и собирает проект.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Angular |
|---|---|
| Большое долгоживущее приложение, много разработчиков | подходит хорошо |
| Нужны маршруты, формы, HTTP, тесты «из коробки» | подходит хорошо |
| Один небольшой виджет на чужой странице | избыточен |
| Статический сайт с текстом | лучше генератор сайтов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проект, компонент, команды |
| [2. Продвинутая теория](advanced.ru.md) | сборка, конфигурации, устройство запуска |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 01-basics-and-cli level 5` |
| 6. Тесты | пока не создан — `/learn angular 01-basics-and-cli level 6` |

## Связанные материалы

- [Трек TypeScript](../../../typescript/modules/07-classes/overview.ru.md)
- [Трек React](../../../react/modules/01-components-and-jsx/overview.ru.md)
- [Angular: шаблоны](../02-templates/overview.ru.md)
- [Angular: внутреннее устройство и миграции](../20-internals-and-migration/overview.ru.md)
