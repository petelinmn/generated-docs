// Task 03: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/price-list'
import * as fixed from '../fixed/price-list'

test('an unknown sku gives NaN', () => {
  expect(old.price({ a: 100 }, 'b')).toBeNaN()
  expect(() => fixed.price({ a: 100 }, 'b')).toThrow('unknown sku')
  expect(() => fixed.price({ a: 100 }, 'toString')).toThrow('unknown sku')
})

test('a zero discount becomes five percent', () => {
  expect(old.price({ a: 1000 }, 'a', 0)).toBe(950)
  expect(fixed.price({ a: 1000 }, 'a', 0)).toBe(1000)
})

test('a fraction of a cent', () => {
  expect(old.price({ a: 999 }, 'a')).toBeCloseTo(949.05)
  expect(fixed.price({ a: 999 }, 'a')).toBe(949)
})

test('the first enum member is falsy', () => {
  expect(old.describe(old.Level.Basic)).toBe('guest')
  expect(fixed.describe(fixed.Level.Basic)).toBe('Basic')
})
