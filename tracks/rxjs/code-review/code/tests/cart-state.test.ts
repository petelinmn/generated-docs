// Task 03: each problem is shown on the original code and checked on the fixed one.
import { Subject } from 'rxjs';
import { expect, test, vi } from 'vitest';
import { type Action, cartState as fixedCart } from '../fixed/cart-state';

// The original keeps state at module level, so every test loads its own copy of the module.
async function freshOriginal(): Promise<typeof fixedCart> {
  vi.resetModules();
  return (await import('../original/cart-state')).cartState;
}

const add = (sku: string): Action => ({ type: 'add', sku });
const remove = (sku: string): Action => ({ type: 'remove', sku });

function drive(cartState: typeof fixedCart, actions: Action[]) {
  const subject = new Subject<Action>();
  const seen: Action[] = [];
  const state$ = cartState(subject, (action) => seen.push(action));
  const snapshots: string[][] = [];
  state$.subscribe((items) => snapshots.push(items));
  for (const action of actions) subject.next(action);
  return { state$, subject, snapshots, seen };
}

test('the seed array is shared by every call and mutated', async () => {
  const originalCart = await freshOriginal();
  const first = drive(originalCart, [add('tea')]);
  expect(first.snapshots[0]).toEqual(['tea']);
  const second = drive(originalCart, []);
  expect(second.snapshots[0]).toEqual(['tea']);

  const third = drive(fixedCart, [add('tea')]);
  expect(drive(fixedCart, []).snapshots).toEqual([[]]);
  expect(third.snapshots).toEqual([[], ['tea']]);
});

test('emitted lists change after the fact', async () => {
  const originalCart = await freshOriginal();
  const before = drive(originalCart, [add('a'), add('b')]);
  expect(before.snapshots[1]).toEqual(['a', 'b']);
  expect(before.snapshots[1]).toBe(before.snapshots[2]);

  const { snapshots } = drive(fixedCart, [add('a'), add('b')]);
  expect(snapshots).toEqual([[], ['a'], ['a', 'b']]);
});

test('removing an unknown SKU removes the last item', async () => {
  const originalCart = await freshOriginal();
  const stale = drive(originalCart, [add('a'), add('b'), remove('zzz')]);
  expect(stale.snapshots.at(-1)).toEqual(['a']);

  const { snapshots } = drive(fixedCart, [add('a'), add('b'), remove('zzz')]);
  expect(snapshots.at(-1)).toEqual(['a', 'b']);
});

test('every subscriber repeats the work on the same array', async () => {
  const originalCart = await freshOriginal();
  const run = (cartState: typeof fixedCart) => {
    const { state$, subject, seen } = drive(cartState, []);
    state$.subscribe(() => {});
    subject.next(add('a'));
    const late: string[][] = [];
    state$.subscribe((items) => late.push([...items]));
    return { handled: seen.length, late };
  };
  // two scans push into the one shared seed, so one action lands in the list twice
  expect(run(originalCart)).toEqual({ handled: 2, late: [['a', 'a']] });
  expect(run(fixedCart)).toEqual({ handled: 1, late: [['a']] });
});
