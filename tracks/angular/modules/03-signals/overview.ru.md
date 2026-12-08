---
title: "03 · Сигналы"
lang: ru
track: angular
kind: module
doc: overview
slug: 03-signals
part: 1
levels: [1, 2, 3, 4]
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Сигналы

🌐 **Русский** · [English](overview.en.md)

> Сигнал (signal) — значение, которое знает, кто его читает. Шаблон, `computed` и `effect` подписываются на сигналы автоматически, поэтому после изменения обновляется только то, что от него зависит.

## Коротко

Порядок вычислений и срабатывания эффектов показаны запуском на Angular 22.3.2.

## Ключевые идеи

- Сигнал читается вызовом: `count()`.
- `computed` ленив и кэширует результат.
- Зависимости определяются по тому, что прочитано.
- `effect` — для внешнего мира, не для вычисления состояния.
- Меняйте значение, а не содержимое объекта.

## Минимальный пример

```ts
import { computed, signal } from '@angular/core';

const price = signal(10);
const quantity = signal(2);
const total = computed(() => price() * quantity());

console.log(total());
quantity.set(5);
price.update((value) => value + 1);
console.log(total());
```

```text
20
55
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Изменяемое состояние | `signal` |
| Производное значение | `computed` |
| Производное, но редактируемое | `linkedSignal` |
| Запись в `localStorage`, лог, сторонняя библиотека | `effect` |
| Потоки событий, отмена, время | RxJS |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | signal, computed, effect |
| [2. Продвинутая теория](advanced.ru.md) | linkedSignal, equal, untracked, подвохи |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 03-signals level 5` |
| 6. Тесты | пока не создан — `/learn angular 03-signals level 6` |

## Связанные материалы

- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [RxJS: Subject и разделение потока](../../../rxjs/modules/07-subjects-and-sharing/overview.ru.md)
- [Состояние и события в React](../../../react/modules/03-state-and-events/overview.ru.md)
- [Angular: взаимодействие компонентов](../04-component-interaction/overview.ru.md)
- [Angular: внедрение зависимостей](../05-dependency-injection/overview.ru.md)
- [Angular: формы](../09-forms/overview.ru.md)
- [Angular: RxJS в Angular](../10-rxjs-in-angular/overview.ru.md)
- [Angular: управление состоянием](../11-state-management/overview.ru.md)
- [Angular: обнаружение изменений](../12-change-detection/overview.ru.md)
- [Angular: внутреннее устройство и миграции](../20-internals-and-migration/overview.ru.md)
