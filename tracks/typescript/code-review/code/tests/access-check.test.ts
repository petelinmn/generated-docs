// Task 07: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/access-check'
import * as fixed from '../fixed/access-check'

test('a promise is always truthy', async () => {
  const member = { role: 'member', projects: ['a'] }
  expect(await old.canEdit(member, 'b')).toBe(true)
  expect(await fixed.canEdit(member, 'b')).toBe(false)
  expect(await fixed.canEdit(member, 'a')).toBe(true)
})

test('any role gets through', async () => {
  expect(await old.canEdit({ role: 'guest' }, 'a')).toBe(true)
  expect(await fixed.canEdit({ role: 'guest' }, 'a')).toBe(false)
})

test('the guard does not check the fields', async () => {
  expect(old.isUser({ role: 'member' })).toBe(true)
  expect(fixed.isUser({ role: 'member' })).toBe(false)
  // A string has its own "includes": "abc" contains "a".
  const forged = { role: 'member', projects: 'abc' }
  expect(fixed.isUser(forged)).toBe(false)
  expect(await fixed.canEdit(forged, 'a')).toBe(false)
})
