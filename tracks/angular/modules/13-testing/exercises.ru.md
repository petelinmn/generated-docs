---
title: "Упражнения: 13 · Тестирование"
lang: ru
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

# Упражнения: 13 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения запущены через `ng test`.

## 1. Переключатель

**Задача:** проверьте, что клик меняет текст кнопки с `off` на `on`.

**Ожидаемый результат:** тест проходит.

<details><summary>Подсказка</summary>

`whenStable` до и после клика.

</details>

<details><summary>Решение</summary>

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

## 2. Подмена логгера

**Задача:** сервис при ошибке сохранения пишет в `Logger`; проверьте это подменой.

**Ожидаемый результат:** тест проходит, `error` вызван один раз.

<details><summary>Подсказка</summary>

`vi.fn`.

</details>

<details><summary>Решение</summary>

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

## 3. Повтор запроса

**Задача:** сервис повторяет `GET` один раз после ошибки; проверьте оба запроса.

**Ожидаемый результат:** результат `ok`.

<details><summary>Подсказка</summary>

Два вызова `expectOne` подряд.

</details>

<details><summary>Решение</summary>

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
