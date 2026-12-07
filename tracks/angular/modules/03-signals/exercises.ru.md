---
title: "Упражнения: 03 · Сигналы"
lang: ru
track: angular
kind: module
doc: exercises
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 03 · Сигналы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в Node.js.

## 1. Конвертер температуры

**Задача:** сигнал по Цельсию и производный по Фаренгейту.

**Ожидаемый результат:** `32`, затем `212`.

<details><summary>Подсказка</summary>

`computed`.

</details>

<details><summary>Решение</summary>

```ts
import { computed, signal } from '@angular/core';

const celsius = signal(0);
const fahrenheit = computed(() => (celsius() * 9) / 5 + 32);

console.log(fahrenheit());
celsius.set(100);
console.log(fahrenheit());
```

```text
32
212
```

</details>

## 2. Сохранение настроек

**Задача:** эффект записывает тему в хранилище при каждом изменении.

**Ожидаемый результат:** `light`, затем `dark`.

<details><summary>Подсказка</summary>

`effect` и `TestBed.tick`.

</details>

<details><summary>Решение</summary>

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const storage = new Map<string, string>();
const theme = signal('light');

TestBed.runInInjectionContext(() => {
  effect(() => storage.set('theme', theme()));
});

TestBed.tick();
console.log(storage.get('theme'));
theme.set('dark');
TestBed.tick();
console.log(storage.get('theme'));
```

```text
light
dark
```

</details>

## 3. Страницы списка

**Задача:** номер страницы сбрасывается на 1 при смене фильтра, но его можно менять вручную.

**Ожидаемый результат:** `1 3 1`.

<details><summary>Подсказка</summary>

`linkedSignal` с `source`.

</details>

<details><summary>Решение</summary>

```ts
import { linkedSignal, signal } from '@angular/core';

const filter = signal('all');
const page = linkedSignal({ source: filter, computation: () => 1 });

const seen = [page()];
page.set(3);
seen.push(page());
filter.set('new');
seen.push(page());
console.log(seen.join(' '));
```

```text
1 3 1
```

</details>
