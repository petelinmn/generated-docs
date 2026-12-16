// Task 05: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/signup-validation.js'
import * as fixed from '../fixed/signup-validation.js'

test('without anchors a part of the string is enough', () => {
  assert.equal(old.isValidName('<script>abc'), true)
  assert.equal(fixed.isValidName('<script>abc'), false)
})

test('a global regex remembers lastIndex', () => {
  old.isValidName('!')
  assert.equal(old.isValidName('alice'), true)
  assert.equal(old.isValidName('alice'), false)
  assert.equal(fixed.isValidName('alice'), true)
  assert.equal(fixed.isValidName('alice'), true)
})

test('undefined is turned into a string', () => {
  old.isValidName('!')
  assert.equal(old.isValidName(undefined), true)
  assert.equal(fixed.isValidName(undefined), false)
})

test('words are treated as patterns and case matters', () => {
  assert.equal(old.findBanned('sysXop'), true)
  assert.equal(old.findBanned('Admin'), false)
  assert.equal(fixed.findBanned('sysXop'), false)
  assert.equal(fixed.findBanned('Admin'), true)
})

test('only the first angle bracket is escaped', () => {
  assert.match(old.welcome('<<img src=x onerror=alert(1)>'), /&lt;<img/)
  assert.doesNotMatch(fixed.welcome('<<img src=x onerror=alert(1)>'), /<img/)
})
