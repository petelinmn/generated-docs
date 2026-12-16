// Task 01: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/order-status'
import * as fixed from '../fixed/order-status'

test('a status has no label', () => {
  expect(old.label('cancelled')).toBeUndefined()
  expect(fixed.label('cancelled')).toBe('Cancelled')
})

test('a cancelled order can be cancelled again', () => {
  expect(old.canCancel('cancelled')).toBe(true)
  expect(fixed.canCancel('cancelled')).toBe(false)
})

test('a cast does not check anything', () => {
  expect(old.parseStatus('refunded')).toBe('refunded')
  expect(() => fixed.parseStatus('refunded')).toThrow('unknown status')
})
