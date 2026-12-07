---
title: "Упражнения: 12 · Паттерны и подвохи"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 12 · Паттерны и подвохи

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Отмена и повтор

**Задача:** из потока действий `push` и `undo` получите историю.

**Ожидаемый результат:** `a / a,b / a`.

<details><summary>Подсказка</summary>

`scan` над массивом.

</details>

<details><summary>Решение</summary>

```ts
import { from, scan, skip, toArray } from 'rxjs';

type Action = { type: 'push'; value: string } | { type: 'undo' };

from<Action[]>([{ type: 'push', value: 'a' }, { type: 'push', value: 'b' }, { type: 'undo' }])
  .pipe(
    scan((history, action) => (action.type === 'push' ? [...history, action.value] : history.slice(0, -1)), [] as string[]),
    toArray(),
  )
  .subscribe((states) => console.log(states.map((s) => s.join()).join(' / ')));
```

```text
a / a,b / a
```

</details>

## 2. Индикатор загрузки

**Задача:** считайте активные запросы и выдавайте `true`, пока их больше нуля.

**Ожидаемый результат:** `false true false`.

<details><summary>Подсказка</summary>

`scan` по `+1`/`-1` и `distinctUntilChanged`.

</details>

<details><summary>Решение</summary>

```ts
import { distinctUntilChanged, map, scan, startWith, Subject } from 'rxjs';

const delta$ = new Subject<1 | -1>();
const loading$ = delta$.pipe(
  scan((active, d) => active + d, 0),
  startWith(0),
  map((active) => active > 0),
  distinctUntilChanged(),
);

const seen: boolean[] = [];
loading$.subscribe((v) => seen.push(v));
delta$.next(1);
delta$.next(1);
delta$.next(-1);
delta$.next(-1);
console.log(seen.join(' '));
```

```text
false true false
```

</details>

## 3. Автосохранение

**Задача:** сохраняйте после паузы 200 мс и по очереди; неизменённый текст не сохраняйте.

**Ожидаемый результат:** `save a`, `save ab`.

<details><summary>Подсказка</summary>

`debounceTime`, `distinctUntilChanged`, `concatMap`.

</details>

<details><summary>Решение</summary>

```ts
import { concatMap, debounceTime, distinctUntilChanged, map, merge, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const edit = (ms: number, text: string) => timer(ms).pipe(map(() => text));
  const save = (text: string) => timer(50).pipe(map(() => `save ${text}`));

  merge(edit(0, 'a'), edit(500, 'ab'), edit(1000, 'ab'))
    .pipe(debounceTime(200), distinctUntilChanged(), concatMap(save))
    .subscribe((v) => console.log(v));
});
```

```text
save a
save ab
```

</details>
