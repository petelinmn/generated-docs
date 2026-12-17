// Task 02: each problem is shown on the original code and checked on the fixed one.
import { defer, delay, Observable, of, throwError } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';
import { expect, test } from 'vitest';
import { pollStatus as fixedPoll } from '../fixed/poll-status';
import { pollStatus as originalPoll } from '../original/poll-status';

type Poll = typeof fixedPoll;

// The server answers with the given statuses one by one after `replyMs`; 'fail' is an error.
function simulate(poll: Poll, statuses: string[], replyMs: number, until = 20_000) {
  const scheduler = new TestScheduler(() => {});
  const emitted: [number, string][] = [];
  const calls: number[] = [];
  let failedAt: number | undefined;
  let completedAt: number | undefined;
  scheduler.run(() => {
    let index = 0;
    const check = () =>
      defer(() => {
        calls.push(scheduler.now());
        const status = statuses[Math.min(index++, statuses.length - 1)];
        return status === 'fail' ? throwError(() => new Error('down')) : of(status).pipe(delay(replyMs));
      });
    const subscription = poll(check).subscribe({
      next: (status) => emitted.push([scheduler.now(), status]),
      error: () => (failedAt = scheduler.now()),
      complete: () => (completedAt = scheduler.now()),
    });
    scheduler.schedule(() => subscription.unsubscribe(), until);
  });
  return { emitted, calls, failedAt, completedAt };
}

test('the final status is dropped', () => {
  const statuses = ['pending', 'done'];
  expect(simulate(originalPoll, statuses, 10).emitted.map(([, s]) => s)).toEqual(['pending']);
  expect(simulate(fixedPoll, statuses, 10).emitted.map(([, s]) => s)).toEqual(['pending', 'done']);
});

test('the first poll waits a second', () => {
  expect(simulate(originalPoll, ['pending'], 10, 5000).calls[0]).toBe(1000);
  expect(simulate(fixedPoll, ['pending'], 10, 5000).calls[0]).toBe(0);
});

test('switchMap cancels a slow poll on every tick', () => {
  // the reply takes 1.5 s, the tick comes every second
  expect(simulate(originalPoll, ['pending'], 1500, 10_000).emitted).toEqual([]);
  const { emitted, calls } = simulate(fixedPoll, ['pending'], 1500, 10_000);
  expect(emitted.length).toBeGreaterThan(0);
  // the busy ticks are skipped: no two polls start within the reply time
  expect(calls.every((at, i) => i === 0 || at - calls[i - 1] >= 1500)).toBe(true);
});

test('a failing poll is retried at once and restarts the timer', () => {
  const before = simulate(originalPoll, ['fail'], 10);
  expect(before.calls).toEqual([1000, 2000, 3000, 4000]);
  expect(before.failedAt).toBe(4000);

  const after = simulate(fixedPoll, ['fail'], 10);
  expect(after.calls).toEqual([0, 2000, 4000, 6000]);
  expect(after.failedAt).toBe(6000);
});

test('unsubscribing stops the polling', () => {
  expect(simulate(fixedPoll, ['pending'], 10, 3500).calls).toEqual([0, 1000, 2000, 3000]);
});
