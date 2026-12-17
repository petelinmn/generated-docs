/**
 * Example: mock functions, fake timers and a partial structural comparison.
 *
 * Module: javascript/15-testing (advanced)
 * Run: node --test "examples/*.test.js"
 */
import { test, mock } from 'node:test';
import assert from 'node:assert/strict';
import { debounce, retry } from './lib/util.js';

test('retry succeeds on the third attempt', async () => {
  const f = mock.fn(async () => 'ok');
  f.mock.mockImplementationOnce(async () => { throw new Error('fail 1'); }, 0);
  f.mock.mockImplementationOnce(async () => { throw new Error('fail 2'); }, 1);
  assert.equal(await retry(f, 5), 'ok');
  assert.equal(f.mock.callCount(), 3);
});

test('retry gives up after times + 1 calls', async () => {
  const f = mock.fn(async () => { throw new Error('always'); });
  await assert.rejects(retry(f, 2), { message: 'always' });
  assert.equal(f.mock.callCount(), 3);
});

test('debounce calls once with the last arguments (fake timers)', (t) => {
  t.mock.timers.enable({ apis: ['setTimeout'] });
  const spy = mock.fn();
  const d = debounce(spy, 100);
  d(1); t.mock.timers.tick(50); d(2); t.mock.timers.tick(99);
  assert.equal(spy.mock.callCount(), 0);
  t.mock.timers.tick(1);
  assert.equal(spy.mock.callCount(), 1);
  assert.deepEqual(spy.mock.calls[0].arguments, [2]);
});

test('partial structural check', () => {
  const user = { id: 1, name: 'A', roles: ['x', 'y'], meta: { created: 1, tz: 'UTC' } };
  assert.partialDeepStrictEqual(user, { id: 1, meta: { tz: 'UTC' } });
});
