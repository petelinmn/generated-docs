// Task 01: each problem is shown on the original code and checked on the fixed one.
import { delay, Observable, of, Subject, throwError } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';
import { expect, test } from 'vitest';
import { suggestions as fixedSuggestions } from '../fixed/search-suggestions';
import { suggestions as originalSuggestions } from '../original/search-suggestions';

type Suggestions = typeof fixedSuggestions;
type Typed = [at: number, text: string];

// Types the given queries at the given virtual times (ms) and returns [time, value] of every emission.
function simulate(suggestions: Suggestions, typed: Typed[], search: (q: string) => Observable<string[]>) {
  const scheduler = new TestScheduler(() => {});
  const emitted: [number, string[]][] = [];
  let failure: unknown;
  scheduler.run(() => {
    const query$ = new Subject<string>();
    suggestions(query$, search).subscribe({
      next: (list) => emitted.push([scheduler.now(), list]),
      error: (error) => (failure = error),
    });
    for (const [at, text] of typed) scheduler.schedule(() => query$.next(text), at);
  });
  return { emitted, failure };
}

const reply = (ms: number) => (q: string) => of([q]).pipe(delay(ms));

test('mergeMap lets a stale reply arrive last', () => {
  const slowThenFast = (q: string) => of([q]).pipe(delay(q === 'ab' ? 600 : 100));
  const typed: Typed[] = [[0, 'ab'], [400, 'abc']];
  // 'ab' is sent at 300 and answers at 900; 'abc' is sent at 700 and answers at 800
  expect(simulate(originalSuggestions, typed, slowThenFast).emitted).toEqual([[800, ['abc']], [900, ['ab']]]);
  expect(simulate(fixedSuggestions, typed, slowThenFast).emitted).toEqual([[800, ['abc']]]);
});

test('repeated and short queries are sent', () => {
  const sent = (suggestions: Suggestions, typed: Typed[]) => {
    const queries: string[] = [];
    simulate(suggestions, typed, (q) => (queries.push(q), reply(10)(q)));
    return queries;
  };
  const typed: Typed[] = [[0, 'ab'], [400, 'ab '], [800, 'a'], [1200, '  ']];
  expect(sent(originalSuggestions, typed)).toEqual(['ab', 'ab ', 'a', '  ']);
  expect(sent(fixedSuggestions, typed)).toEqual(['ab']);
});

test('one failed search ends the whole stream', () => {
  const flaky = (q: string) => (q === 'bad' ? throwError(() => new Error('boom')) : reply(10)(q));
  const typed: Typed[] = [[0, 'bad'], [500, 'good']];
  const before = simulate(originalSuggestions, typed, flaky);
  expect(before.failure).toBeInstanceOf(Error);
  expect(before.emitted).toEqual([]);

  const after = simulate(fixedSuggestions, typed, flaky);
  expect(after.failure).toBeUndefined();
  expect(after.emitted).toEqual([[300, []], [810, ['good']]]);
});
