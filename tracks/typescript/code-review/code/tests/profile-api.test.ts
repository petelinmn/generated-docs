// Task 02: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/profile-api'
import * as fixed from '../fixed/profile-api'

test('the response is not validated', () => {
  expect(old.parseProfile('{"login": "x"}').name).toBeUndefined()
  expect(() => fixed.parseProfile('{"login": "x"}')).toThrow('invalid profile')
  expect(() => fixed.parseProfile('null')).toThrow('invalid profile')
})

test('a missing address crashes', () => {
  expect(() => old.city({ name: 'a' })).toThrow(TypeError)
  expect(fixed.city({ name: 'a' })).toBe('unknown')
})

test('undefined instead of null', () => {
  expect(old.domain({ name: 'a' })).toBeUndefined()
  expect(fixed.domain({ name: 'a' })).toBeNull()
  expect(old.domain({ name: 'a', email: 'broken' })).toBeUndefined()
  expect(fixed.domain({ name: 'a', email: 'broken' })).toBeNull()
})
