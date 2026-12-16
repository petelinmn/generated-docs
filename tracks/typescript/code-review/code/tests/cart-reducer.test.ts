// Task 04: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/cart-reducer'
import * as fixed from '../fixed/cart-reducer'

const state = () => ({ items: [{ id: 'a', quantity: 1 }, { id: 'b', quantity: 1 }] })

test('increasing keeps the same reference', () => {
  const before = state()
  expect(old.reduce(before, { type: 'add', id: 'a' })).toBe(before)
  const next = fixed.reduce(state(), { type: 'add', id: 'a' })
  expect(next.items[0]!.quantity).toBe(2)
})

test('the previous state is modified', () => {
  const before = state()
  old.reduce(before, { type: 'add', id: 'c' })
  expect(before.items).toHaveLength(3)
  const other = state()
  fixed.reduce(other, { type: 'add', id: 'c' })
  expect(other.items).toHaveLength(2)
})

test('removing a missing item removes the last one', () => {
  expect(old.reduce(state(), { type: 'remove', id: 'x' }).items.map((i) => i.id)).toEqual(['a'])
  const before = state()
  expect(fixed.reduce(before, { type: 'remove', id: 'x' })).toBe(before)
})

test('clear is forgotten', () => {
  expect(old.reduce(state(), { type: 'clear' }).items).toHaveLength(2)
  expect(fixed.reduce(state(), { type: 'clear' }).items).toHaveLength(0)
})
