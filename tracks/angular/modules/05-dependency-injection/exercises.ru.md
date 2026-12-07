---
title: "Упражнения: 05 · Внедрение зависимостей"
lang: ru
track: angular
kind: module
doc: exercises
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 05 · Внедрение зависимостей

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Журнал

**Задача:** сервис накапливает сообщения; два вызова из разных мест видны в одном списке.

**Ожидаемый результат:** `start,stop`.

<details><summary>Подсказка</summary>

`@Service()`.

</details>

<details><summary>Решение</summary>

```ts
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Journal {
  readonly entries: string[] = [];
}

const write = (message: string) => TestBed.runInInjectionContext(() => inject(Journal).entries.push(message));

write('start');
write('stop');
console.log(TestBed.inject(Journal).entries.join());
```

```text
start,stop
```

</details>

## 2. Настраиваемый приветствующий

**Задача:** приветствие берётся из токена со значением по умолчанию, которое можно заменить.

**Ожидаемый результат:** `Hello, Ann` и `Hi, Ann`.

<details><summary>Подсказка</summary>

Токен с `factory`.

</details>

<details><summary>Решение</summary>

```ts
import { inject, InjectionToken, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const GREETING = new InjectionToken<string>('greeting', { factory: () => 'Hello' });

@Service()
class Greeter {
  private readonly greeting = inject(GREETING);
  greet = (name: string) => `${this.greeting}, ${name}`;
}

console.log(TestBed.inject(Greeter).greet('Ann'));

TestBed.resetTestingModule();
TestBed.configureTestingModule({ providers: [{ provide: GREETING, useValue: 'Hi' }] });
console.log(TestBed.inject(Greeter).greet('Ann'));
```

```text
Hello, Ann
Hi, Ann
```

</details>

## 3. Плагины форматирования

**Задача:** соберите форматтеры через `multi` и примените по очереди.

**Ожидаемый результат:** `[TEA]`.

<details><summary>Подсказка</summary>

`reduce` по массиву.

</details>

<details><summary>Решение</summary>

```ts
import { InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type Format = (text: string) => string;
const FORMATS = new InjectionToken<Format[]>('formats');

TestBed.configureTestingModule({
  providers: [
    { provide: FORMATS, multi: true, useValue: (t: string) => t.toUpperCase() },
    { provide: FORMATS, multi: true, useValue: (t: string) => `[${t}]` },
  ],
});

console.log(TestBed.inject(FORMATS).reduce((text, format) => format(text), 'tea'));
```

```text
[TEA]
```

</details>
