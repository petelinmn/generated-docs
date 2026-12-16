// Task 02: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/settings-merge.js'
import * as fixed from '../fixed/settings-merge.js'

test('a shallow copy lets defaults change', () => {
  old.buildSettings({ theme: { color: 'red' } })
  assert.equal(old.DEFAULTS.theme.color, 'red')
  fixed.buildSettings({ theme: { color: 'red' } })
  assert.equal(fixed.DEFAULTS.theme.color, 'blue')
})

test('prototype pollution', () => {
  old.buildSettings(JSON.parse('{"__proto__": {"isAdmin": true}}'))
  assert.equal({}.isAdmin, true)
  delete Object.prototype.isAdmin
  fixed.buildSettings(JSON.parse('{"__proto__": {"isAdmin": true}}'))
  assert.equal({}.isAdmin, undefined)
})

test('arrays and null', () => {
  assert.deepEqual(old.buildSettings({ list: [1, 2] }).list, { 0: 1, 1: 2 })
  assert.deepEqual(fixed.buildSettings({ list: [1, 2] }).list, [1, 2])
  assert.deepEqual(old.buildSettings({ theme: null }).theme, { color: 'red', size: 12 })
  assert.equal(fixed.buildSettings({ theme: null }).theme, null)
})

test('a disabled flag counts as enabled', () => {
  assert.equal(old.isEnabled({ flags: { beta: false } }, 'beta'), true)
  assert.equal(old.isEnabled({ flags: {} }, 'toString'), true)
  assert.equal(fixed.isEnabled({ flags: { beta: false } }, 'beta'), false)
  assert.equal(fixed.isEnabled({ flags: {} }, 'toString'), false)
})
