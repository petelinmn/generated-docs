---
title: "12 · Обнаружение изменений"
lang: ru
track: angular
kind: module
doc: overview
slug: 12-change-detection
part: 2
levels: [1, 2, 3, 4]
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Обнаружение изменений

🌐 **Русский** · [English](overview.en.md)

> Angular перерисовывает шаблон не от любого изменения данных, а по уведомлению: изменился сигнал, сработал обработчик из шаблона, пришёл новый вход. Зная список уведомлений, можно объяснить любой «не обновляющийся» экран.

## Коротко

В Angular 22 приложения по умолчанию работают без zone.js (zoneless), а стратегия компонентов по умолчанию — OnPush. Прежняя стратегия «проверять всегда» называется `Eager`.

## Ключевые идеи

- Сигнал в шаблоне — основной способ обновления.
- Обработчик события из шаблона тоже уведомляет Angular.
- Присваивание поля из таймера — нет; новое значение появится только вместе со следующей проверкой представления.
- Входы сравниваются по ссылке.
- DOM обновляется не сразу, а при проверке.

## Минимальный пример

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-demo', template: `{{ plain }} / {{ reactive() }}` })
class Demo {
  plain = 'old';
  readonly reactive = signal('old');
}

const fixture = await render(Demo);
const demo = fixture.componentInstance;

demo.plain = 'new'; // nothing tells Angular about it
await fixture.whenStable();
console.log(html(fixture));

demo.reactive.set('new'); // schedules a check of this view
await fixture.whenStable();
console.log(html(fixture));
```

```text
old / old
new / new
```

## Когда использовать и когда нет

| Ситуация | Что делать |
|---|---|
| Состояние шаблона | сигнал |
| Observable | `async` или `toSignal` |
| Старый код меняет обычное поле | `markForCheck` |
| Нужен обновлённый DOM | `afterNextRender` |
| Очень частые обновления одного блока | `detach` и ручная проверка, после замеров |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | когда обновляется шаблон |
| [2. Продвинутая теория](advanced.ru.md) | OnPush, порядок проверки, отладка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 12-change-detection level 5` |
| 6. Тесты | пока не создан — `/learn angular 12-change-detection level 6` |

## Связанные материалы

- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [10 · RxJS в Angular](../../modules/10-rxjs-in-angular/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)
- [Angular: производительность](../15-performance/overview.ru.md)
- [Angular: внутреннее устройство и миграции](../20-internals-and-migration/overview.ru.md)
