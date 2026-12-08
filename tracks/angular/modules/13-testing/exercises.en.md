---
title: "Exercises: 13 · Testing"
lang: en
track: angular
kind: module
doc: exercises
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# Exercises: 13 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run with `ng test`.

## 1. A toggle

**Task:** check that a click changes the button text from `off` to `on`.

**Expected result:** the test passes.

<details><summary>Hint</summary>

`whenStable` before and after the click.

</details>

<details><summary>Solution</summary>

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-toggle', template: `<button (click)="on.set(!on())">{{ on() ? 'on' : 'off' }}</button>` })
class Toggle {
  protected readonly on = signal(false);
}

describe('Toggle', () => {
  it('switches on click', async () => {
    const fixture = TestBed.createComponent(Toggle);
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;
    expect(button.textContent).toBe('off');
    button.click();
    await fixture.whenStable();
    expect(button.textContent).toBe('on');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Toggle > switches on click
Test Files  1 passed (1)
Tests  1 passed (1)
```

</details>

## 2. A fake logger

**Task:** a service logs to `Logger` when saving fails; check it with a fake.

**Expected result:** the test passes, `error` is called once.

<details><summary>Hint</summary>

`vi.fn`.

</details>

<details><summary>Solution</summary>

```ts
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Logger {
  error(message: string): void {
    console.error(message);
  }
}

@Service()
class Saver {
  private readonly logger = inject(Logger);
  save(value: string): boolean {
    if (value) return true;
    this.logger.error('empty value');
    return false;
  }
}

describe('Saver', () => {
  it('logs a rejected value', () => {
    const logger = { error: vi.fn() };
    TestBed.configureTestingModule({ providers: [{ provide: Logger, useValue: logger }] });
    expect(TestBed.inject(Saver).save('')).toBe(false);
    expect(logger.error).toHaveBeenCalledExactlyOnceWith('empty value');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Saver > logs a rejected value
Test Files  1 passed (1)
Tests  1 passed (1)
```

</details>

## 3. A retried request

**Task:** a service retries a `GET` once after an error; check both requests.

**Expected result:** the result is `ok`.

<details><summary>Hint</summary>

Two `expectOne` calls in a row.

</details>

<details><summary>Solution</summary>

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom, retry } from 'rxjs';

@Service()
class Status {
  private readonly http = inject(HttpClient);
  check(): Promise<string> {
    return firstValueFrom(this.http.get<string>('/api/status').pipe(retry(1)));
  }
}

describe('Status', () => {
  it('retries once', async () => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    const backend = TestBed.inject(HttpTestingController);

    const result = TestBed.inject(Status).check();
    backend.expectOne('/api/status').flush('', { status: 503, statusText: 'Unavailable' });
    backend.expectOne('/api/status').flush('ok');

    expect(await result).toBe('ok');
    backend.verify();
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Status > retries once
Test Files  1 passed (1)
Tests  1 passed (1)
```

</details>
