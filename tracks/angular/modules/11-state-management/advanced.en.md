---
title: "11 · State management: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · State management: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). State protection, nesting, entities and async work.

## State is protected

```ts
import { patchState, signalStore, withState } from '@ngrx/signals';

const CounterStore = signalStore(withState({ count: 0 }));

export function reset(store: InstanceType<typeof CounterStore>): void {
  patchState(store, { count: 0 });
}
```

```text
main.ts:6:14 - error TS2345: Argument of type '{ count: Signal<number>; } & StateSource<{ count: number; }>' is not assignable to parameter of type 'WritableStateSource<{ count: number; }>'.
  The types of '[STATE_SOURCE].count' are incompatible between these types.
    Type 'Signal<number>' is missing the following properties from type 'WritableSignal<number>': set, update, asReadonly, [ɵWRITABLE_SIGNAL]

6   patchState(store, { count: 0 });
               ~~~~~
```

Only the store's methods may change state.

## Nested signals and a store per component

```ts
import { Component, inject } from '@angular/core';
import { getState, patchState, signalStore, withMethods, withState } from '@ngrx/signals';
import { render, html } from './harness';

const SettingsStore = signalStore(
  withState({ user: { name: 'Ann', theme: 'light' } }),
  withMethods((store) => ({
    toggle(): void {
      patchState(store, ({ user }) => ({ user: { ...user, theme: user.theme === 'light' ? 'dark' : 'light' } }));
    },
  })),
);

@Component({
  selector: 'app-settings',
  providers: [SettingsStore], // one store per component instance
  template: `<button (click)="store.toggle()">{{ store.user.name() }}: {{ store.user.theme() }}</button>`,
})
class Settings {
  readonly store = inject(SettingsStore);
}

const fixture = await render(Settings);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
console.log(JSON.stringify(getState(fixture.componentInstance.store)));
```

```text
<button>Ann: light</button>
<button>Ann: dark</button>
{"user":{"name":"Ann","theme":"dark"}}
```

Nested objects are available as separate signals: `store.user.theme()`.

## Props and hooks

```ts
import { Component, computed, inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { signalStore, withComputed, withHooks, withProps, withState } from '@ngrx/signals';

const PREFIX = new InjectionToken<string>('prefix', { factory: () => 'session' });

const SessionStore = signalStore(
  withState({ id: 7 }),
  withProps(() => ({ prefix: inject(PREFIX) })), // non-state members
  withComputed(({ id, prefix }) => ({ key: computed(() => `${prefix}-${id()}`) })),
  withHooks({
    onInit: (store) => console.log('init', store.key()),
    onDestroy: () => console.log('destroy'),
  }),
);

@Component({ selector: 'app-page', providers: [SessionStore], template: `` })
class Page {
  protected readonly store = inject(SessionStore);
}

const fixture = TestBed.createComponent(Page);
fixture.destroy();
```

```text
init session-7
destroy
```

## Entities

```ts
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withMethods } from '@ngrx/signals';
import { addEntities, removeEntity, setEntity, updateEntity, withEntities } from '@ngrx/signals/entities';

type User = { id: number; name: string };

const UsersStore = signalStore(
  { providedIn: 'root' },
  withEntities<User>(),
  withMethods((store) => ({
    load: (users: User[]) => patchState(store, addEntities(users)),
    rename: (id: number, name: string) => patchState(store, updateEntity({ id, changes: { name } })),
    save: (user: User) => patchState(store, setEntity(user)),
    remove: (id: number) => patchState(store, removeEntity(id)),
  })),
);

const store = TestBed.inject(UsersStore);
const show = () => console.log(JSON.stringify(store.ids()), store.entities().map((u) => u.name).join());

store.load([{ id: 1, name: 'Ann' }, { id: 2, name: 'Bob' }]);
store.load([{ id: 1, name: 'ignored' }]); // addEntities keeps existing ones
show();
store.rename(1, 'Anna');
store.save({ id: 3, name: 'Cid' });
store.remove(2);
show();
console.log(store.entityMap()[3]?.name);
```

```text
[1,2] Ann,Bob
[1,3] Anna,Cid
Cid
```

## rxMethod

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, EMPTY, pipe, switchMap, tap } from 'rxjs';

type State = { hits: string[]; status: 'idle' | 'loading' | 'done' | 'failed' };

const SearchStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ hits: [], status: 'idle' }),
  withMethods((store, http = inject(HttpClient)) => ({
    search: rxMethod<string>(
      pipe(
        tap(() => patchState(store, { status: 'loading' })),
        switchMap((q) =>
          http.get<string[]>('/api/search', { params: { q } }).pipe(
            tap((hits) => patchState(store, { hits, status: 'done' })),
            catchError(() => {
              patchState(store, { status: 'failed' });
              return EMPTY; // keep the outer stream alive
            }),
          ),
        ),
      ),
    ),
  })),
);

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const store = TestBed.inject(SearchStore);

const query = signal('tea');
TestBed.runInInjectionContext(() => store.search(query)); // follows the signal
TestBed.tick();
console.log(store.status());
backend.expectOne('/api/search?q=tea').flush(null, { status: 500, statusText: 'Error' });
console.log(store.status());

query.set('jam');
TestBed.tick();
backend.expectOne('/api/search?q=jam').flush(['strawberry']);
console.log(store.status(), store.hits().join());
```

```text
loading
failed
done strawberry
```

`catchError` sits inside `switchMap`: search keeps working after an error.

## A write race

```ts
import { signal } from '@angular/core';

const balance = signal(100);
const delay = () => new Promise((resolve) => setTimeout(resolve, 5));

// Wrong: a value read before await is stale by the time it is written.
async function spendStale(amount: number) {
  const current = balance();
  await delay();
  balance.set(current - amount);
}

// Right: update() reads at the moment of writing.
async function spend(amount: number) {
  await delay();
  balance.update((current) => current - amount);
}

await Promise.all([spendStale(10), spendStale(20)]);
console.log('stale:', balance());
balance.set(100);
await Promise.all([spend(10), spend(20)]);
console.log('update:', balance());
```

```text
stale: 80
update: 70
```

## Related materials

- [Expert theory](expert.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [Context and reducers in React](../../../react/modules/08-context-and-reducers/overview.en.md)

## Sources

- [SignalStore](https://ngrx.io/guide/signals/signal-store)
- [NgRx source](https://github.com/ngrx/platform/tree/main/modules/signals)
- [Signals](https://angular.dev/guide/signals)
