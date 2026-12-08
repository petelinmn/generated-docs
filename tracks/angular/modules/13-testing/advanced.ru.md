---
title: "13 · Тестирование: продвинутая теория"
lang: ru
track: angular
kind: module
doc: advanced
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# 13 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Подмена зависимости

```ts
import { Component, inject, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Greeter {
  load(): Promise<string> {
    return Promise.reject(new Error('real network'));
  }
}

@Component({ selector: 'app-hello', template: `<p>{{ text() }}</p>` })
class Hello {
  protected readonly text = signal('');
  constructor() {
    inject(Greeter).load().then((t) => this.text.set(t));
  }
}

describe('Hello', () => {
  it('shows the greeting from a fake', async () => {
    const fake = { load: vi.fn().mockResolvedValue('Hi!') };
    TestBed.configureTestingModule({ providers: [{ provide: Greeter, useValue: fake }] });

    const fixture = TestBed.createComponent(Hello);

    await expect.poll(() => fixture.nativeElement.textContent).toBe('Hi!');
    expect(fake.load).toHaveBeenCalledOnce();
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Hello > shows the greeting from a fake
Test Files  1 passed (1)
Tests  1 passed (1)
```

## Провайдеры компонента

```ts
import { Component, inject, Injectable } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Injectable()
class Clock {
  now(): string {
    return 'real time';
  }
}

@Component({ selector: 'app-time', providers: [Clock], template: `{{ clock.now() }}` })
class Time {
  protected readonly clock = inject(Clock);
}

const fake = { provide: Clock, useValue: { now: () => '12:00' } };

describe('Time', () => {
  it('ignores a module-level replacement', async () => {
    TestBed.configureTestingModule({ providers: [fake] });
    const fixture = TestBed.createComponent(Time);
    await fixture.whenStable();
    expect(fixture.nativeElement.textContent).toBe('real time');
  });

  it('needs an override of the component providers', async () => {
    TestBed.overrideComponent(Time, { set: { providers: [fake] } });
    const fixture = TestBed.createComponent(Time);
    await fixture.whenStable();
    expect(fixture.nativeElement.textContent).toBe('12:00');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Time > ignores a module-level replacement
✓ |my-app| src/demo.spec.ts > Time > needs an override of the component providers
Test Files  1 passed (1)
Tests  2 passed (2)
```

## HTTP

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';

@Service()
class Users {
  private readonly http = inject(HttpClient);
  names(page: number): Promise<string[]> {
    return firstValueFrom(this.http.get<string[]>('/api/users', { params: { page } }));
  }
}

describe('Users', () => {
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    backend = TestBed.inject(HttpTestingController);
  });
  afterEach(() => backend.verify()); // fails on unexpected requests

  it('asks for the page', async () => {
    const result = TestBed.inject(Users).names(2);
    const request = backend.expectOne('/api/users?page=2');
    expect(request.request.method).toBe('GET');
    request.flush(['Ann']);
    expect(await result).toEqual(['Ann']);
  });

  it('passes the server error on', async () => {
    const result = TestBed.inject(Users).names(1);
    backend.expectOne('/api/users?page=1').flush('boom', { status: 500, statusText: 'Server Error' });
    await expect(result).rejects.toMatchObject({ status: 500 });
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Users > asks for the page
✓ |my-app| src/demo.spec.ts > Users > passes the server error on
Test Files  1 passed (1)
Tests  2 passed (2)
```

Порядок провайдеров важен: `provideHttpClientTesting()` идёт после `provideHttpClient()`.

## Маршруты

```ts
import { Component, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `user {{ id() }}` })
class UserPage {
  readonly id = input.required<string>();
}

@Component({ template: `login` })
class LoginPage {}

describe('routes', () => {
  beforeEach(() =>
    TestBed.configureTestingModule({
      providers: [
        provideRouter(
          [
            { path: 'users/:id', component: UserPage },
            { path: 'login', component: LoginPage },
            { path: 'admin', canActivate: [() => TestBed.inject(Router).parseUrl('/login')], component: UserPage },
          ],
          withComponentInputBinding(),
        ),
      ],
    }),
  );

  it('binds the parameter to the input', async () => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/users/7', UserPage);
    expect(harness.routeNativeElement?.textContent).toBe('user 7');
  });

  it('redirects from a guarded route', async () => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/admin');
    expect(TestBed.inject(Router).url).toBe('/login');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > routes > binds the parameter to the input
✓ |my-app| src/demo.spec.ts > routes > redirects from a guarded route
Test Files  1 passed (1)
Tests  2 passed (2)
```

## Таймеры

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-toast', template: `{{ text() }}` })
class Toast {
  protected readonly text = signal('saved');
  constructor() {
    setTimeout(() => this.text.set(''), 3000);
  }
}

describe('Toast', () => {
  beforeEach(() => vi.useFakeTimers());
  afterEach(() => vi.useRealTimers());

  it('disappears after 3 s', async () => {
    const fixture = TestBed.createComponent(Toast);
    const textAfter = (ms: number) => {
      vi.advanceTimersByTime(ms);
      TestBed.tick(); // render now instead of waiting for the scheduler
      return fixture.nativeElement.textContent;
    };

    expect(textAfter(2999)).toBe('saved');
    expect(textAfter(1)).toBe('');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Toast > disappears after 3 s
Test Files  1 passed (1)
Tests  1 passed (1)
```

Планировщик Angular тоже использует таймеры, поэтому после перемотки отрисовку вызывают явно.

## Эффекты

```ts
import { effect, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Theme {
  readonly name = signal('light');
  readonly applied: string[] = [];
  constructor() {
    effect(() => this.applied.push(this.name()));
  }
}

describe('Theme', () => {
  it('runs the effect on tick', () => {
    const theme = TestBed.inject(Theme);
    expect(theme.applied).toEqual([]);
    TestBed.tick();
    theme.name.set('dark');
    TestBed.tick();
    expect(theme.applied).toEqual(['light', 'dark']);
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Theme > runs the effect on tick
Test Files  1 passed (1)
Tests  1 passed (1)
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)
- [Тестирование в React](../../../react/modules/10-testing/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Testing overview](https://angular.dev/guide/testing)
- [Component testing scenarios](https://angular.dev/guide/testing/components-scenarios)
- [Component harnesses](https://angular.dev/guide/testing/component-harnesses-overview)
- [HTTP testing](https://angular.dev/guide/http/testing)
- [Vitest vi](https://vitest.dev/api/vi)
