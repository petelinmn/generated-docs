---
title: "13 · Testing: advanced"
lang: en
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

# 13 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Replacements, HTTP, routes and time.

## Replacing a dependency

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

## Component providers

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

Provider order matters: `provideHttpClientTesting()` comes after `provideHttpClient()`.

## Routes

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

## Timers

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

Angular's scheduler uses timers too, so after advancing them the render is triggered explicitly.

## Effects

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

## Related materials

- [Expert theory](expert.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)
- [Testing in React](../../../react/modules/10-testing/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Testing overview](https://angular.dev/guide/testing)
- [Component testing scenarios](https://angular.dev/guide/testing/components-scenarios)
- [Component harnesses](https://angular.dev/guide/testing/component-harnesses-overview)
- [HTTP testing](https://angular.dev/guide/http/testing)
- [Vitest vi](https://vitest.dev/api/vi)
