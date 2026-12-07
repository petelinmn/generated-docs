---
title: "Exercises: 05 · Dependency injection"
lang: en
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

# Exercises: 05 · Dependency injection

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A journal

**Task:** a service collects messages; two calls from different places land in one list.

**Expected result:** `start,stop`.

<details><summary>Hint</summary>

`@Service()`.

</details>

<details><summary>Solution</summary>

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

## 2. A configurable greeter

**Task:** the greeting comes from a token with a default that can be overridden.

**Expected result:** `Hello, Ann` and `Hi, Ann`.

<details><summary>Hint</summary>

A token with a `factory`.

</details>

<details><summary>Solution</summary>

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

## 3. Formatting plugins

**Task:** gather formatters with `multi` and apply them in order.

**Expected result:** `[TEA]`.

<details><summary>Hint</summary>

`reduce` over the array.

</details>

<details><summary>Solution</summary>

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
