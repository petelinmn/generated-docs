---
title: "14 · Стили и анимации: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Стили и анимации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## animate.enter и animate.leave

В jsdom нет `Element.getAnimations`, и без него Angular пропускает анимации. Для трёх примеров ниже тестовое окружение добавило заглушку `Element.prototype.getAnimations = () => []`. В браузере она не нужна.

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-note',
  styles: `
    .fade-in { animation: fade 200ms }
    .fade-out { animation: fade 200ms reverse }
    @keyframes fade { from { opacity: 0 } }
  `,
  template: `@if (open()) { <p animate.enter="fade-in" animate.leave="fade-out">saved</p> }`,
})
class Note {
  readonly open = signal(false);
}

TestBed.configureTestingModule({ animationsEnabled: true }); // off in tests by default
const fixture = TestBed.createComponent(Note);
const dom = () => (fixture.nativeElement as HTMLElement).innerHTML.replace(/<!--.*?-->| _ng[\w-]+=""/g, '');
const wait = () => new Promise((resolve) => setTimeout(resolve, 50));
await fixture.whenStable();

fixture.componentInstance.open.set(true);
await fixture.whenStable();
console.log('entering:', dom());
await wait();
console.log('entered: ', dom());

fixture.componentInstance.open.set(false);
await fixture.whenStable();
console.log('leaving: ', dom());
await wait();
console.log('left:    ', JSON.stringify(dom()));
```

```text
entering: <p class="fade-in">saved</p>
entered:  <p class="">saved</p>
leaving:  <p class="fade-out">saved</p>
left:     ""
```

Элемент удаляется только после анимации ухода.

## Своя анимация через событие

```ts
import { AnimationCallbackEvent, Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-note', template: `@if (open()) { <p (animate.leave)="leave($event)">bye</p> }` })
class Note {
  readonly open = signal(true);
  finish = () => {};

  protected leave(event: AnimationCallbackEvent): void {
    console.log('leave handler for', event.target.tagName);
    this.finish = () => event.animationComplete(); // call it when your animation ends
  }
}

TestBed.configureTestingModule({ animationsEnabled: true });
const fixture = TestBed.createComponent(Note);
const text = () => JSON.stringify((fixture.nativeElement as HTMLElement).textContent);
const wait = () => new Promise((resolve) => setTimeout(resolve, 50));
await fixture.whenStable();

fixture.componentInstance.open.set(false);
await fixture.whenStable();
console.log('condition is false, element:', text());
fixture.componentInstance.finish();
await wait();
console.log('after animationComplete:', text());
```

```text
leave handler for P
condition is false, element: "bye"
after animationComplete: ""
```

## Страховочный таймаут

```ts
import { AnimationCallbackEvent, Component, MAX_ANIMATION_TIMEOUT, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-note', template: `@if (open()) { <p (animate.leave)="forget($event)">bye</p> }` })
class Note {
  readonly open = signal(true);
  protected forget(_: AnimationCallbackEvent): void {} // animationComplete is never called
}

TestBed.configureTestingModule({
  animationsEnabled: true,
  providers: [{ provide: MAX_ANIMATION_TIMEOUT, useValue: 100 }], // 4000 by default
});
const fixture = TestBed.createComponent(Note);
const text = () => JSON.stringify((fixture.nativeElement as HTMLElement).textContent);
const wait = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));
await fixture.whenStable();

fixture.componentInstance.open.set(false);
await wait(20);
console.log(text());
await wait(300);
console.log(text());
```

```text
"bye"
""
```

## Справочник и ограничения

| Форма | Пример |
|---|---|
| статический класс | `animate.enter="fade-in"` |
| выражение | `[animate.leave]="leaveClass()"` |
| обработчик | `(animate.leave)="leave($event)"` |
| в `host` | на самом элементе компонента |

| Ограничение | Следствие |
|---|---|
| удаляется элемент с дочерними компонентами | их внутренние `animate.leave` не выполняются |
| ожидание дочерних анимаций ухода | только в том же шаблоне |
| старые анимации (`@angular/animations`) | помечены устаревшими с 20.2; не смешивать в одном компоненте |
| тесты | анимации выключены, пока не задан `animationsEnabled` |

> ⚠️ Проверить: 

## Подвохи

- `::ng-deep` без `:host` перед ним меняет всю страницу.
- Стили родителя не доходят до разметки дочернего компонента.
- Элемент компонента по умолчанию строчный: задайте `:host { display: block }`.
- `[style.color]="null"` стирает и статический стиль.
- Объект в `[class]` или `[style]` нужно заменять новым, а не менять на месте.
- Анимация `width` и `height` дороже, чем `transform` и `opacity`.
- Уважайте настройку `prefers-reduced-motion`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Где действуют `styles` компонента?</summary>

В его шаблоне.

→ [основы](basics.ru.md#где-писать-стили)

</details>

<details><summary>2. Как задать ширину в пикселях из кода?</summary>

`[style.width.px]`.

→ [основы](basics.ru.md#привязки-классов-и-стилей)

</details>

<details><summary>3. Что такое `:host`?</summary>

Элемент самого компонента.

→ [основы](basics.ru.md#элемент-компонента)

</details>

<details><summary>4. Как достигается изоляция?</summary>

Атрибутами в разметке и селекторах.

→ [продвинутая](advanced.ru.md#как-работает-изоляция)

</details>

<details><summary>5. Что делает `None`?</summary>

Стили становятся глобальными.

→ [продвинутая](advanced.ru.md#режимы-инкапсуляции)

</details>

<details><summary>6. `[style.color]="null"` при статическом `color`?</summary>

Цвета не будет.

→ [продвинутая](advanced.ru.md#приоритет-привязок)

</details>

<details><summary>7. Кто сильнее: `host` или статический стиль в шаблоне родителя?</summary>

Шаблон родителя.

→ [продвинутая](advanced.ru.md#привязка-в-host-против-шаблона)

</details>

<details><summary>8. Когда удаляется элемент с `animate.leave`?</summary>

После анимации.

→ [эксперт](expert.ru.md#animateenter-и-animateleave)

</details>

<details><summary>9. Что обязательно в обработчике ухода?</summary>

Вызвать `animationComplete`.

→ [эксперт](expert.ru.md#своя-анимация-через-событие)

</details>

<details><summary>10. Таймаут по умолчанию?</summary>

4 секунды.

→ [эксперт](expert.ru.md#страховочный-таймаут)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [Браузер: DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

## Источники

- [Component styling](https://angular.dev/guide/components/styling)
- [Class and style bindings](https://angular.dev/guide/templates/binding)
- [Enter and leave animations](https://angular.dev/guide/animations)
- [prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion)
