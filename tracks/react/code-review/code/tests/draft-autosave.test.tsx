// Task 03: each problem is shown on the original code and checked on the fixed one.
import { act, fireEvent, render, screen } from '@testing-library/react';
import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import { Draft as FixedDraft } from '../fixed/draft-autosave';
import { Draft as OriginalDraft } from '../original/draft-autosave';

beforeEach(() => vi.useFakeTimers());
afterEach(() => vi.useRealTimers());

const type = (text: string) => fireEvent.change(screen.getByLabelText('Draft'), { target: { value: text } });
const wait = (ms: number) => act(() => vi.advanceTimersByTime(ms));

test('the interval saves the text from the first render', () => {
  const save = vi.fn();
  render(<OriginalDraft save={save} />);
  type('hello');
  wait(5000);
  expect(save.mock.calls).toEqual([['']]);
  wait(5000);
  expect(save).toHaveBeenCalledTimes(2);
  expect(screen.getByText('Saved: 1')).toBeDefined();
});

test('the interval is never cleared', () => {
  const save = vi.fn();
  const { unmount } = render(<OriginalDraft save={save} />);
  unmount();
  wait(10_000);
  expect(save).toHaveBeenCalledTimes(2);
  expect(vi.getTimerCount()).toBe(1);
});

test('the fixed draft saves the latest text once, after a pause', () => {
  const save = vi.fn();
  render(<FixedDraft save={save} />);
  type('he');
  wait(3000);
  type('hello');
  wait(3000);
  expect(save).not.toHaveBeenCalled();
  wait(2000);
  expect(save.mock.calls).toEqual([['hello']]);
  wait(20_000);
  expect(save).toHaveBeenCalledTimes(1);
  expect(screen.getByText('Saved: 1')).toBeDefined();
});

test('the fixed draft stops on unmount', () => {
  const save = vi.fn();
  const { unmount } = render(<FixedDraft save={save} />);
  type('hello');
  unmount();
  wait(10_000);
  expect(save).not.toHaveBeenCalled();
  expect(vi.getTimerCount()).toBe(0);
});
