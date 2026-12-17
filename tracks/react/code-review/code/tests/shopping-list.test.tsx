// Task 01: each problem is shown on the original code and checked on the fixed one.
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test } from 'vitest';
import { ShoppingList as FixedList } from '../fixed/shopping-list';
import { ShoppingList as OriginalList } from '../original/shopping-list';

const lists = { original: OriginalList, fixed: FixedList };

async function add(name: string) {
  await userEvent.type(screen.getByLabelText('New item'), `${name}{Enter}`);
}

test('the parent array is modified', async () => {
  const originalInitial = ['milk'];
  const original = render(<OriginalList initial={originalInitial} />);
  await add('tea');
  expect(originalInitial).toEqual(['milk', 'tea']);
  original.unmount();

  const fixedInitial = ['milk'];
  render(<FixedList initial={fixedInitial} />);
  await add('tea');
  expect(fixedInitial).toEqual(['milk']);
});

test('empty, padded and duplicate names', async () => {
  const names = (list: HTMLElement) => [...list.querySelectorAll('li')].map((li) => li.firstChild?.textContent);

  render(<OriginalList initial={['milk']} />);
  await add(' ');
  await add('milk');
  expect(names(screen.getByRole('list'))).toEqual(['milk', ' ', 'milk']);
});

test('fixed list validates the names', async () => {
  render(<FixedList initial={['milk']} />);
  await add(' ');
  await add('milk');
  await add('  tea  ');
  expect(screen.getAllByRole('listitem').map((li) => li.firstChild?.textContent)).toEqual(['milk', 'tea']);
  expect(screen.getByText('Items: 2')).toBeDefined();
});

test('the counter forgets removals', async () => {
  for (const [kind, List] of Object.entries(lists)) {
    const { unmount } = render(<List initial={['a', 'b']} />);
    await userEvent.click(screen.getByText('Remove a'));
    expect(screen.queryByText('Items: 1')).toBe(kind === 'fixed' ? screen.getByText('Items: 1') : null);
    unmount();
  }
});

test('a note moves to another item after a removal', async () => {
  const { unmount } = render(<OriginalList initial={['a', 'b']} />);
  await userEvent.type(screen.getByLabelText('Note for a'), 'for a only');
  await userEvent.click(screen.getByText('Remove a'));
  expect((screen.getByLabelText('Note for b') as HTMLInputElement).value).toBe('for a only');
  unmount();

  render(<FixedList initial={['a', 'b']} />);
  await userEvent.type(screen.getByLabelText('Note for a'), 'for a only');
  await userEvent.click(screen.getByText('Remove a'));
  expect((screen.getByLabelText('Note for b') as HTMLInputElement).value).toBe('');
});
