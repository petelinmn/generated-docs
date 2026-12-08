---
title: "Упражнения: 20 · Внутреннее устройство и миграции"
lang: ru
track: angular
kind: module
doc: exercises
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# Упражнения: 20 · Внутреннее устройство и миграции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Исправить пропущенный вход

**Задача:** переведите `title` на сигнал и сохраните сужение типа в шаблоне.

**Ожидаемый результат:** `HELLO`.

<details><summary>Подсказка</summary>

`@if (title(); as value)`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, input, inputBinding } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-title',
  template: `@if (title(); as value) { {{ value.toUpperCase() }} } @else { untitled }`,
})
class Title {
  readonly title = input<string>();
}

const fixture = TestBed.createComponent(Title, { bindings: [inputBinding('title', () => 'hello')] });
await fixture.whenStable();
console.log(fixture.nativeElement.textContent.trim());
```

```text
HELLO
```

</details>

## 2. Посчитать пересчёты

**Задача:** покажите, что `computed` не пересчитывается при повторном чтении.

**Ожидаемый результат:** `1`, затем `2`.

<details><summary>Подсказка</summary>

Счётчик внутри функции.

</details>

<details><summary>Решение</summary>

```ts
import { computed, signal } from '@angular/core';

const items = signal([1, 2]);
let runs = 0;
const sum = computed(() => (runs++, items().reduce((a, b) => a + b, 0)));

sum();
sum();
console.log(runs);
items.update((l) => [...l, 3]);
sum();
console.log(runs);
```

```text
1
2
```

</details>

## 3. Мутация и граф

**Задача:** покажите, что `push` в массив сигнала не обновляет `computed`, а новый массив обновляет.

**Ожидаемый результат:** `1`, затем `3`.

<details><summary>Подсказка</summary>

Ссылка та же.

</details>

<details><summary>Решение</summary>

```ts
import { computed, signal } from '@angular/core';

const list = signal([1]);
const length = computed(() => list().length);
length();

list().push(2);
console.log(length());
list.set([...list(), 3]);
console.log(length());
```

```text
1
3
```

</details>
