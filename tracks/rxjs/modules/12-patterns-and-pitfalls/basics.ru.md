---
title: "12 · Паттерны и подвохи: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Паттерны и подвохи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Основные паттерны.

## Состояние

```ts
import { distinctUntilChanged, map, scan, shareReplay, startWith, Subject } from 'rxjs';

type State = { count: number; user: string };
type Action = { type: 'add' } | { type: 'login'; user: string };

const initial: State = { count: 0, user: 'guest' };
const reduce = (state: State, action: Action): State =>
  action.type === 'add' ? { ...state, count: state.count + 1 } : { ...state, user: action.user };

const actions$ = new Subject<Action>();
const state$ = actions$.pipe(
  scan(reduce, initial),
  startWith(initial),
  shareReplay({ bufferSize: 1, refCount: false }),
);
state$.subscribe(); // keep the state alive from the start

const count$ = state$.pipe(
  map((s) => s.count),
  distinctUntilChanged(),
);
count$.subscribe((v) => console.log('count', v));

actions$.next({ type: 'add' });
actions$.next({ type: 'login', user: 'ann' }); // count did not change
actions$.next({ type: 'add' });
state$.subscribe((s) => console.log('late subscriber', s.count, s.user));
```

```text
count 0
count 1
count 2
late subscriber 2 ann
```

## Поиск по вводу

```ts
import { catchError, debounceTime, distinctUntilChanged, filter, map, merge, NEVER, of, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  const type = (ms: number, text: string) => timer(ms).pipe(map(() => text));
  const input$ = merge(type(0, 'r'), type(100, 'rx'), type(200, 'rxj'), type(900, 'rxj '), type(1500, 'boom'), type(2000, 'rxjs'), NEVER); // an input field never completes

  const search = (q: string) =>
    timer(100).pipe(
      map(() => {
        if (q === 'boom') throw new Error('500');
        return `results for ${q}`;
      }),
    );

  input$
    .pipe(
      map((text) => text.trim()),
      filter((text) => text.length >= 2),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap((q) => search(q).pipe(catchError(() => of(`failed for ${q}`)))),
    )
    .subscribe((v) => log(v));
});
```

```text
600 results for rxj
1900 failed for boom
2400 results for rxjs
```

## Остановка подписок

```ts
import { map, Subject, takeUntil } from 'rxjs';

class Widget {
  readonly #destroy$ = new Subject<void>();

  constructor(source$: Subject<number>) {
    source$
      .pipe(
        map((x) => x * 2),
        takeUntil(this.#destroy$), // keep it last
      )
      .subscribe({ next: (v) => console.log('got', v), complete: () => console.log('stopped') });
  }

  destroy(): void {
    this.#destroy$.next();
    this.#destroy$.complete();
  }
}

const source$ = new Subject<number>();
const widget = new Widget(source$);
source$.next(1);
widget.destroy();
source$.next(2);
console.log('observed:', source$.observed);
```

```text
got 2
stopped
observed: false
```

## Без вложенных подписок

```ts
import { map, of, switchMap } from 'rxjs';

const id$ = of(1);
const load = (id: number) => of(`item ${id}`);

// Wrong: nested subscribe has no cancellation or error path.
id$.subscribe((id) => load(id).subscribe((v) => console.log('nested', v)));

// Right: one chain, one subscription.
id$.pipe(switchMap(load), map((v) => `flat ${v}`)).subscribe((v) => console.log(v));
```

```text
nested item 1
flat item 1
```

## Мост к промисам

```ts
import { firstValueFrom, from, lastValueFrom } from 'rxjs';

const values$ = from([1, 2, 3]);

console.log(await firstValueFrom(values$), await lastValueFrom(values$));
```

```text
1 3
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Subject и разделение потока](../../modules/07-subjects-and-sharing/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [Устаревшее API и переход](https://rxjs.dev/deprecations)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
