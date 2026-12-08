---
title: "04 · Взаимодействие компонентов: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Взаимодействие компонентов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Проекция создаётся всегда

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-heavy', template: `heavy` })
class Heavy {
  constructor() {
    console.log('Heavy created');
  }
}

@Component({
  selector: 'app-panel',
  template: `@if (open()) { <ng-content /> }`,
})
class Panel {
  readonly open = signal(false);
}

@Component({
  selector: 'app-root',
  imports: [Panel, Heavy],
  template: `<app-panel><app-heavy /></app-panel>`,
})
class App {}

console.log(html(await render(App)));
```

```text
Heavy created
<app-panel></app-panel>
```

Компонент создан, хотя панель закрыта: проецируемое содержимое принадлежит родителю. Для ленивого содержимого используют `ng-template` или `@defer`.

## События компонента не всплывают

```ts
import { Component, output, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-child', template: `<button (click)="saved.emit()">Save</button>` })
class Child {
  readonly saved = output<void>();
}

@Component({
  selector: 'app-root',
  imports: [Child],
  template: `
    <section (saved)="seen('section')" (click)="seen('click on section')">
      <app-child (saved)="seen('app-child')" />
    </section>
  `,
})
class App {
  readonly log = signal<string[]>([]);
  protected seen(where: string): void {
    this.log.update((l) => [...l, where]);
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
console.log(fixture.componentInstance.log().join(' | '));
```

```text
app-child | click on section
```

Нативный `click` дошёл до `section`, а `saved` услышал только тот, кто подписан на сам `app-child`.

## Выходы и RxJS

```ts
import { Component, output } from '@angular/core';
import { outputFromObservable, outputToObservable } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { map, Subject } from 'rxjs';

@Component({ selector: 'app-search', template: `` })
class Search {
  readonly input$ = new Subject<string>();
  readonly query = outputFromObservable(this.input$.pipe(map((v) => v.trim())));
  readonly cleared = output<void>();
}

const fixture = TestBed.createComponent(Search);
const search = fixture.componentInstance;

search.query.subscribe((v) => console.log('query', v));
outputToObservable(search.cleared).subscribe(() => console.log('cleared'));

search.input$.next('  tea ');
search.cleared.emit();
```

```text
query tea
cleared
```

## Входы в тестах

```ts
import { Component, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Component({ selector: 'app-hello', template: `Hello, {{ name() }}` })
class Hello {
  readonly name = input.required<string>();
}

const fixture = TestBed.createComponent(Hello);
fixture.componentRef.setInput('name', 'Ann');
await fixture.whenStable();
console.log(html(fixture));
```

```text
Hello, Ann
```

## Справочник

| API | Заметки |
|---|---|
| `input(d, { alias, transform })` | только в инициализаторе поля |
| `input.required<T>()` | отсутствие привязки — ошибка сборки |
| `model(d)`, `model.required()` | есть `alias`, нет `transform` |
| `output<T>({ alias })` | `emit`, `subscribe` |
| `viewChild`, `viewChildren` | свой шаблон |
| `contentChild`, `contentChildren` | спроецированное |
| `viewChild.required` | без `undefined` в типе |
| опция `read` | что вернуть: `ElementRef`, `TemplateRef`, сервис |
| `ngProjectAs` | выбрать слот под чужим селектором |

| Порядок при создании |
|---|
| `constructor`, `ngOnChanges`, `ngOnInit`, `ngDoCheck`, `ngAfterContentInit`, `ngAfterContentChecked`, `ngAfterViewInit`, `ngAfterViewChecked`, затем `afterNextRender` и `afterEveryRender` |

Колбэки `afterNextRender` и `afterEveryRender` не выполняются при серверном рендеринге. Запросы не пересекают границы компонентов. Декораторы `@Input`, `@Output`, `@ViewChild` по-прежнему работают и встречаются в старом коде.

> ⚠️ Проверить: 

## Подвохи

- `amount="5"` передаёт строку; для числа нужны скобки или `numberAttribute`.
- `disabled="false"` без `booleanAttribute` — непустая, то есть истинная, строка.
- Обязательный вход, прочитанный в конструкторе через метод, бросает `NG0950`.
- Мутация объекта из входа меняет данные родителя и не вызывает обновления.
- `@if` вокруг `ng-content` не отменяет создание содержимого.
- Имя выхода, совпадающее с нативным событием, путает читателя.
- Хуки компонента и директив на одном элементе не имеют гарантированного порядка.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Можно ли записать в `input`?</summary>

Нет.

→ [основы](basics.ru.md#входы)

</details>

<details><summary>2. Когда обнаружится пропущенный обязательный вход?</summary>

При компиляции.

→ [основы](basics.ru.md#компилятор-проверяет-входы)

</details>

<details><summary>3. Что приходит в `$event` выхода?</summary>

Аргумент `emit`.

→ [основы](basics.ru.md#выходы)

</details>

<details><summary>4. Когда виден запасной контент `ng-content`?</summary>

Когда слот пуст.

→ [основы](basics.ru.md#проекция-контента)

</details>

<details><summary>5. Что раньше: `ngOnChanges` или `ngOnInit`?</summary>

`ngOnChanges`.

→ [основы](basics.ru.md#жизненный-цикл)

</details>

<details><summary>6. Какой выход создаёт `model` с именем `x`?</summary>

`xChange`.

→ [продвинутая](advanced.ru.md#model)

</details>

<details><summary>7. Видит ли `contentChildren` вложенных по умолчанию?</summary>

Нет.

→ [продвинутая](advanced.ru.md#запросы-к-спроецированному)

</details>

<details><summary>8. Где впервые доступны входы?</summary>

В `ngOnInit`.

→ [продвинутая](advanced.ru.md#входы-ещё-не-готовы-в-конструкторе)

</details>

<details><summary>9. Создаётся ли скрытый спроецированный компонент?</summary>

Да.

→ [эксперт](expert.ru.md#проекция-создаётся-всегда)

</details>

<details><summary>10. Всплывает ли `output`?</summary>

Нет.

→ [эксперт](expert.ru.md#события-компонента-не-всплывают)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [Пропсы и композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)

## Источники

- [Inputs](https://angular.dev/guide/components/inputs)
- [Outputs](https://angular.dev/guide/components/outputs)
- [Content projection](https://angular.dev/guide/components/content-projection)
- [Queries](https://angular.dev/guide/components/queries)
- [Lifecycle](https://angular.dev/guide/components/lifecycle)
