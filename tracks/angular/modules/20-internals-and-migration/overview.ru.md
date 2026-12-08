---
title: "20 · Внутреннее устройство и миграции"
lang: ru
track: angular
kind: module
doc: overview
slug: 20-internals-and-migration
part: 3
levels: [1, 2, 3, 4]
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 20 · Внутреннее устройство и миграции

🌐 **Русский** · [English](overview.en.md)

> Компилятор превращает шаблон в обычные функции JavaScript, а сигналы образуют граф зависимостей. Понимая это, проще читать ошибки и профили. Переходить на новые API помогают готовые миграции.

## Коротко

Вывод компилятора получен `ngc`, миграции запущены Angular CLI 22.3 на примере старого компонента.

## Ключевые идеи

- Шаблон компилируется в функцию с режимами создания и обновления.
- `computed` ленив и пересчитывается по факту чтения.
- Зависимости определяются заново при каждом вычислении.
- Обновляйте по одной мажорной версии через `ng update`.
- Миграции делают большую часть работы, но не всю.

## Минимальный пример

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-hello',
  template: `<h1>Hello, {{ name() }}</h1>
    @if (open()) { <p>details</p> }
    <button (click)="open.set(!open())">toggle</button>`,
})
export class Hello {
  readonly name = signal('Ann');
  readonly open = signal(false);
}
```

```js
function Hello_Conditional_2_Template(rf, ctx) { if (rf & 1) {
    i0.ɵɵdomElementStart(0, "p");
    i0.ɵɵtext(1, "details");
    i0.ɵɵdomElementEnd();
} }

// inside Hello.ɵcmp = ɵɵdefineComponent({ ... })
template: function Hello_Template(rf, ctx) { if (rf & 1) {
            i0.ɵɵdomElementStart(0, "h1");
            i0.ɵɵtext(1);
            i0.ɵɵdomElementEnd();
            i0.ɵɵconditionalCreate(2, Hello_Conditional_2_Template, 2, 0, "p");
            i0.ɵɵdomElementStart(3, "button", 0);
            i0.ɵɵdomListener("click", function Hello_Template_button_click_3_listener() { return ctx.open.set(!ctx.open()); });
            i0.ɵɵtext(4, "toggle");
            i0.ɵɵdomElementEnd();
        } if (rf & 2) {
            i0.ɵɵadvance();
            i0.ɵɵtextInterpolate1("Hello, ", ctx.name());
            i0.ɵɵadvance();
            i0.ɵɵconditional(ctx.open() ? 2 : -1);
        } }
```

## Когда использовать и когда нет

| Задача | Где смотреть |
|---|---|
| обновить версию | `ng update`, руководство по обновлению |
| перейти на сигналы и новый синтаксис | схемы `ng generate @angular/core:…` |
| понять странную ошибку шаблона | сгенерированный код и номер NG |
| найти лишние пересчёты | граф сигналов, профиль |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | обновление версии и миграции |
| [2. Продвинутая теория](advanced.ru.md) | что генерирует компилятор, граф сигналов |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 20-internals-and-migration level 5` |
| 6. Тесты | пока не создан — `/learn angular 20-internals-and-migration level 6` |

## Связанные материалы

- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
