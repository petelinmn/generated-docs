---
title: "Exercises: 19 · Application architecture"
lang: en
track: angular
kind: module
doc: exercises
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Exercises: 19 · Application architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A presentational rating

**Task:** input `value`, output `rate`; the parent owns the state.

**Expected result:** `3`, then `4`.

<details><summary>Hint</summary>

Do not store the value inside.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input, output, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-rating', template: `<button (click)="rate.emit(value() + 1)">{{ value() }}</button>` })
class Rating {
  readonly value = input.required<number>();
  readonly rate = output<number>();
}

@Component({
  selector: 'app-page',
  imports: [Rating],
  template: `<app-rating [value]="stars()" (rate)="stars.set($event)" />`,
})
class Page {
  protected readonly stars = signal(3);
}

const fixture = await render(Page);
const button = (fixture.nativeElement as HTMLElement).querySelector('button')!;
console.log(button.textContent);
button.click();
await fixture.whenStable();
console.log(button.textContent);
```

```text
3
4
```

</details>

## 2. Swapping storage

**Task:** a settings service depends on an abstraction; plug in an in-memory implementation.

**Expected result:** `dark`.

<details><summary>Hint</summary>

An abstract class as the token.

</details>

<details><summary>Solution</summary>

```ts
import { inject, Injectable, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

abstract class KeyValue {
  abstract get(key: string): string | undefined;
  abstract set(key: string, value: string): void;
}

@Injectable()
class MemoryKeyValue extends KeyValue {
  private readonly map = new Map<string, string>();
  get(key: string) {
    return this.map.get(key);
  }
  set(key: string, value: string) {
    this.map.set(key, value);
  }
}

@Service()
class Settings {
  private readonly storage = inject(KeyValue);
  get theme(): string {
    return this.storage.get('theme') ?? 'light';
  }
  set theme(value: string) {
    this.storage.set('theme', value);
  }
}

TestBed.configureTestingModule({ providers: [{ provide: KeyValue, useClass: MemoryKeyValue }] });
const settings = TestBed.inject(Settings);
settings.theme = 'dark';
console.log(settings.theme);
```

```text
dark
```

</details>

## 3. A provide function with options

**Task:** `provideGreeting('Hi')` and a service using the value.

**Expected result:** `Hi, Ann`.

<details><summary>Hint</summary>

`makeEnvironmentProviders`.

</details>

<details><summary>Solution</summary>

```ts
import { inject, InjectionToken, makeEnvironmentProviders, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const WORD = new InjectionToken<string>('word', { factory: () => 'Hello' });
const provideGreeting = (word: string) => makeEnvironmentProviders([{ provide: WORD, useValue: word }]);

@Service()
class Greeter {
  private readonly word = inject(WORD);
  greet(name: string): string {
    return `${this.word}, ${name}`;
  }
}

TestBed.configureTestingModule({ providers: [provideGreeting('Hi')] });
console.log(TestBed.inject(Greeter).greet('Ann'));
```

```text
Hi, Ann
```

</details>
