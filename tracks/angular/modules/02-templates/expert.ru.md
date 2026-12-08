---
title: "02 · Шаблоны: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Шаблоны: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Выражения

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <p>{{ user.address?.city }} | {{ user.address?.city ?? 'unknown' }}</p>
    <p>{{ \`\${user.name}!\` }} {{ typeof user.name }} {{ 'name' in user }}</p>
    <p>{{ numbers.filter((n) => n % 2 === 1).join() }} {{ 2 ** 3 }}</p>
    <p>{{ [...numbers, 4].length }}</p>
  `,
})
class App {
  protected readonly user: { name: string; address?: { city: string } } = { name: 'Ann' };
  protected readonly numbers = [1, 2, 3];
}

console.log(html(await render(App)));
```

```text
<p> | unknown</p><p>Ann! string true</p><p>1,3 8</p><p>4</p>
```

## Нет глобальных объектов

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ Math.round(value) }}`,
})
export class App {
  protected readonly value = 1.5;
}
```

```text
main.ts:5:17 - error TS2339: Property 'Math' does not exist on type 'App'.

5   template: `{{ Math.round(value) }}`,
                  ~~~~
```

В шаблоне видны члены компонента, переменные шаблона, `undefined` и `$any`. Всё остальное передавайте через поле класса или пайп.

## Присваивание только в событиях

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ count = 5 }}`,
})
export class App {
  protected count = 0;
}
```

```text
main.ts:5:14 - error NG5002: Parser Error: Bindings cannot contain assignments at column 10 in [ count = 5 ] in main.ts@4:13

5   template: `{{ count = 5 }}`,
               ~~~~~~~~~~~~~~~
```

## Забытые скобки сигнала

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `<button [disabled]="busy">Send</button>`, // should be busy()
})
class App {
  protected readonly busy = signal(false);
}

console.log(html(await render(App)));
```

```text
<button disabled="">Send</button>
```

Кнопка выключена, хотя в сигнале `false`: функция истинна. Сборка при этом проходит — компилятор выдаёт только предупреждение `NG8109: busy is a function and should be invoked`. Читайте предупреждения. В `@if` та же ошибка уже останавливает компиляцию:

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `@if (busy) { <p>Wait</p> }`,
})
export class App {
  protected readonly busy = signal(false);
}
```

```text
main.ts:5:19 - error TS2774: This condition will always return true since this function is always defined. Did you mean to call it instead?

5   template: `@if (busy) { <p>Wait</p> }`,
                    ~~~~

main.ts:5:19 - warning NG8109: busy is a function and should be invoked: busy()}. Find more at https://v22.angular.dev/extended-diagnostics/NG8109

5   template: `@if (busy) { <p>Wait</p> }`,
                    ~~~~
```

## Справочник

| Синтаксис | Назначение |
|---|---|
| `{{ expr }}` | текст |
| `[prop]="expr"` | свойство DOM или вход компонента |
| `[attr.name]` | атрибут; `null` и `undefined` удаляют его |
| `[class.x]`, `[class]` | классы |
| `[style.x.unit]`, `[style]` | стили |
| `(event)="statement"` | обработчик |
| `[(x)]` | двусторонняя привязка |
| `#ref` | ссылка на элемент или компонент |
| `@let a = expr;` | локальная переменная |

| Переменная `@for` | Значение |
|---|---|
| `$index` | номер с нуля |
| `$count` | сколько всего |
| `$first`, `$last` | края |
| `$even`, `$odd` | чётность номера |

В выражениях нет `new`, побитовых операторов, деструктуризации, объявлений и стрелочных функций с телом в фигурных скобках. `break` и `continue` в `@for` отсутствуют. С версии 22 `?.` даёт `undefined`, как в JavaScript; раньше давал `null`.

> ⚠️ Проверить: 

## Старый синтаксис

В существующих проектах встречаются структурные директивы `*ngIf`, `*ngFor`, `*ngSwitch` и директивы `ngClass`, `ngStyle` из `CommonModule`. Новые блоки `@if`, `@for`, `@switch` не требуют импортов, а вместо `trackBy` используют выражение `track`.

Привязки массивов и объектов в `[class]` и `[style]` сравниваются по ссылке: изменение объекта на месте не обновит DOM — создавайте новый.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Исполнится ли HTML из `{{ }}`?</summary>

Нет.

→ [основы](basics.ru.md#интерполяция)

</details>

<details><summary>2. Что делает `[attr.title]="null"`?</summary>

Удаляет атрибут.

→ [основы](basics.ru.md#свойства-и-атрибуты)

</details>

<details><summary>3. Как поймать только Enter?</summary>

`(keyup.enter)`.

→ [основы](basics.ru.md#события)

</details>

<details><summary>4. Что делает `as` в `@if`?</summary>

Даёт имя результату.

→ [основы](basics.ru.md#условия)

</details>

<details><summary>5. Когда показывается `@empty`?</summary>

Когда список пуст.

→ [основы](basics.ru.md#списки)

</details>

<details><summary>6. Зачем `track`?</summary>

Сопоставлять элементы с узлами DOM.

→ [продвинутая](advanced.ru.md#зачем-track)

</details>

<details><summary>7. Есть ли проваливание в `@switch`?</summary>

Нет.

→ [продвинутая](advanced.ru.md#switch)

</details>

<details><summary>8. Что проверяет `@default never;`?</summary>

Что разобраны все варианты.

→ [продвинутая](advanced.ru.md#проверка-полноты)

</details>

<details><summary>9. Доступен ли `Math` в шаблоне?</summary>

Нет.

→ [эксперт](expert.ru.md#нет-глобальных-объектов)

</details>

<details><summary>10. Что будет, если забыть скобки у сигнала в `[disabled]`?</summary>

Только предупреждение, а кнопка всегда выключена.

→ [эксперт](expert.ru.md#забытые-скобки-сигнала)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [JSX и компоненты в React](../../../react/modules/01-components-and-jsx/overview.ru.md)

## Источники

- [Binding](https://angular.dev/guide/templates/binding)
- [Event listeners](https://angular.dev/guide/templates/event-listeners)
- [Control flow](https://angular.dev/guide/templates/control-flow)
- [Variables](https://angular.dev/guide/templates/variables)
- [Expression syntax](https://angular.dev/guide/templates/expression-syntax)
