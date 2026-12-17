// Task 02: each problem is shown on the original code and checked on the fixed one.
import { act, render, screen } from '@testing-library/react';
import { expect, test } from 'vitest';
import { Profile as FixedProfile, type User } from '../fixed/user-profile';
import { Profile as OriginalProfile } from '../original/user-profile';

// Every call to load() returns a promise that the test settles by hand.
function server() {
  const calls: { id: string; signal: AbortSignal; resolve: (user: User) => void; reject: () => void }[] = [];
  const load = (id: string, signal: AbortSignal) =>
    new Promise<User>((resolve, reject) => calls.push({ id, signal, resolve, reject: () => reject(new Error('down')) }));
  return { calls, load };
}

test('a slow reply to an old id overwrites the new one', async () => {
  const { calls, load } = server();
  const { rerender } = render(<OriginalProfile id="1" load={load} />);
  rerender(<OriginalProfile id="2" load={load} />);
  await act(async () => calls[1].resolve({ name: 'Bob' }));
  await act(async () => calls[0].resolve({ name: 'Ann' }));
  expect(screen.getByRole('heading').textContent).toBe('Ann');
});

test('the fixed profile ignores the stale reply and cancels the request', async () => {
  const { calls, load } = server();
  const { rerender } = render(<FixedProfile id="1" load={load} />);
  rerender(<FixedProfile id="2" load={load} />);
  expect(calls[0].signal.aborted).toBe(true);
  await act(async () => calls[1].resolve({ name: 'Bob' }));
  await act(async () => calls[0].resolve({ name: 'Ann' }));
  expect(screen.getByRole('heading').textContent).toBe('Bob');
});

test('the previous name stays while the next user loads', async () => {
  for (const [Profile, expected] of [[OriginalProfile, 'Ann'], [FixedProfile, 'Loading…']] as const) {
    const { calls, load } = server();
    const { rerender, unmount } = render(<Profile id="1" load={load} />);
    await act(async () => calls[0].resolve({ name: 'Ann' }));
    rerender(<Profile id="2" load={load} />);
    expect(screen.getByRole('heading').textContent).toBe(expected);
    unmount();
  }
});

test('an error leaves the spinner for ever and the rejection unhandled', async () => {
  const unhandled: unknown[] = [];
  const listener = (reason: unknown) => unhandled.push(reason);
  process.on('unhandledRejection', listener);

  const original = server();
  render(<OriginalProfile id="1" load={original.load} />);
  await act(async () => original.calls[0].reject());
  await new Promise((resolve) => setTimeout(resolve, 20));
  process.off('unhandledRejection', listener);
  expect(screen.getByRole('heading').textContent).toBe('Loading…');
  expect(unhandled).toHaveLength(1);
});

test('the fixed profile reports an error', async () => {
  const { calls, load } = server();
  render(<FixedProfile id="1" load={load} />);
  await act(async () => calls[0].reject());
  expect(screen.getByRole('heading').textContent).toBe('Failed to load');
});

test('a new load function is not picked up', async () => {
  const first = server();
  const second = server();
  const { rerender } = render(<OriginalProfile id="1" load={first.load} />);
  rerender(<OriginalProfile id="1" load={second.load} />);
  expect(second.calls).toHaveLength(0);

  const third = server();
  const fourth = server();
  const view = render(<FixedProfile id="1" load={third.load} />);
  view.rerender(<FixedProfile id="1" load={fourth.load} />);
  expect(fourth.calls).toHaveLength(1);
});
