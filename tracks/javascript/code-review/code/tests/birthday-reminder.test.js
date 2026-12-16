// Task 04: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/birthday-reminder.js'
import * as fixed from '../fixed/birthday-reminder.js'

test('months are counted from zero and not padded', () => {
  assert.match(old.addDays('2026-03-15', 1), /^2026-2-\d\d$/)
  assert.equal(fixed.addDays('2026-03-15', 1), '2026-03-16')
  assert.equal(fixed.addDays('2026-12-31', 1), '2027-01-01')
})

test('two Date objects are never equal', () => {
  assert.equal(old.isDue('2026-05-01', '2026-05-01'), false)
  assert.equal(fixed.isDue('2026-05-01', '2026-05-01'), true)
})

test('NaN is not equal to itself', () => {
  assert.ok(Number.isNaN(old.parseId('abc')))
  assert.equal(old.parseId('12abc'), 12)
  assert.throws(() => fixed.parseId('abc'))
  assert.throws(() => fixed.parseId('12abc'))
})
