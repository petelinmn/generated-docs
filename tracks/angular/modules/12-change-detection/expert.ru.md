---
title: "12 · Обнаружение изменений: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Обнаружение изменений: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Список уведомлений

| Уведомление | Пример |
|---|---|
| изменение сигнала, прочитанного шаблоном | `count.set(1)` |
| обработчик в шаблоне или `host` | `(click)="save()"` |
| `ChangeDetectorRef.markForCheck` | также вызывает `AsyncPipe` |
| `ComponentRef.setInput` | динамические компоненты |
| присоединение «грязного» представления | вставка шаблона |

| Не уведомляет |
|---|
| присваивание поля в `setTimeout`, промисе, подписке |
| изменение объекта или массива на месте |
| `setValue` реактивной формы сам по себе |
| событие, повешенное через `addEventListener` вручную |

| Проверка OnPush-поддерева | Когда |
|---|---|
| новый вход | другая ссылка по `Object.is` |
| событие внутри поддерева | в компоненте или потомке |
| `markForCheck` | в поддереве |
| сигнал | только читающие его представления |

## Отсоединение

```ts
import { ChangeDetectorRef, Component, inject, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-ticker', template: `{{ price() }}` })
class Ticker {
  readonly cdr = inject(ChangeDetectorRef);
  readonly price = signal(1);
}

const fixture = await render(Ticker);
const ticker = fixture.componentInstance;

ticker.cdr.detach(); // the view leaves the automatic tree
ticker.price.set(2);
await fixture.whenStable();
console.log('detached:', html(fixture));

ticker.cdr.detectChanges(); // check it by hand
console.log('by hand:', html(fixture));

ticker.cdr.reattach();
ticker.price.set(3);
await fixture.whenStable();
console.log('reattached:', html(fixture));
```

```text
detached: 1
by hand: 2
reattached: 3
```

## PendingTasks и стабильность

```ts
import { Component, inject, PendingTasks, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-data', template: `{{ value() }}` })
class Data {
  private readonly tasks = inject(PendingTasks);
  readonly value = signal('loading');

  constructor() {
    // The application is not stable until the task finishes.
    this.tasks.run(async () => {
      await new Promise((resolve) => setTimeout(resolve, 20));
      this.value.set('ready');
    });
  }
}

const fixture = await render(Data);
console.log(html(fixture));
```

```text
ready
```

`whenStable` и серверный рендеринг ждут такие задачи; запросы `HttpClient` и навигация учитываются сами.

## NG0100

```ts
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';

class Counter {
  private i = 0;
  get next() {
    return ++this.i; // a template read with a side effect
  }
}

@Component({ selector: 'app-eager', changeDetection: ChangeDetectionStrategy.Eager, template: `{{ next }}` })
class Eager extends Counter {}

@Component({ selector: 'app-push', template: `{{ next }}` })
class Push extends Counter {}

for (const type of [Push, Eager]) {
  try {
    TestBed.createComponent(type).detectChanges();
    console.log(type.name, 'no error');
  } catch (e) {
    console.log(type.name, (e as Error).message.slice(0, 6));
  }
}
```

```text
Push no error
Eager NG0100
```

Режим разработки проверяет представление второй раз и сравнивает значения. В этом запуске ошибку дал только `Eager`: «чистое» OnPush-представление повторно не проверяется, и та же ошибка осталась незамеченной.

## Работа без zone.js

| Тема | Что учесть |
|---|---|
| `NgZone.onStable`, `onMicrotaskEmpty`, `onUnstable` | не срабатывают; замена — `afterNextRender` |
| `NgZone.run`, `runOutsideAngular` | убирать не обязательно |
| переход старого приложения | удалить `zone.js` из `polyfills` и зависимостей |
| тесты | `await fixture.whenStable()` вместо `detectChanges()` |
| поиск пропущенных уведомлений | `provideCheckNoChangesConfig({ exhaustive: true, interval })`, developer preview |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Обновит ли экран присваивание обычного поля?</summary>

Само по себе нет.

→ [основы](basics.ru.md#уведомление-а-не-наблюдение)

</details>

<details><summary>2. Почему поле, изменённое в обработчике, видно?</summary>

Обработчик помечает представление.

→ [основы](basics.ru.md#обработчики-событий)

</details>

<details><summary>3. Увидит ли дочерний компонент мутацию объекта-входа?</summary>

Нет.

→ [основы](basics.ru.md#входы-сравниваются-по-ссылке)

</details>

<details><summary>4. Что делает `async` при новом значении?</summary>

`markForCheck`.

→ [основы](basics.ru.md#asyncpipe)

</details>

<details><summary>5. Что обновится при изменении сигнала?</summary>

Читающие его представления.

→ [продвинутая](advanced.ru.md#обновляется-только-читающий)

</details>

<details><summary>6. Как называется прежняя стратегия `Default`?</summary>

`Eager`.

→ [продвинутая](advanced.ru.md#onpush-и-eager)

</details>

<details><summary>7. Сколько проверок после двух `set` подряд?</summary>

Одна.

→ [продвинутая](advanced.ru.md#изменения-объединяются)

</details>

<details><summary>8. Где читать обновлённый DOM?</summary>

В `afterNextRender`.

→ [продвинутая](advanced.ru.md#dom-после-отрисовки)

</details>

<details><summary>9. Зачем `PendingTasks`?</summary>

Чтобы стабильность учитывала асинхронную работу.

→ [эксперт](expert.ru.md#pendingtasks-и-стабильность)

</details>

<details><summary>10. Что значит NG0100?</summary>

Значение изменилось между проверками.

→ [эксперт](expert.ru.md#ng0100)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [10 · RxJS в Angular](../../modules/10-rxjs-in-angular/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)

## Источники

- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [afterNextRender](https://angular.dev/api/core/afterNextRender)
- [PendingTasks](https://angular.dev/api/core/PendingTasks)
