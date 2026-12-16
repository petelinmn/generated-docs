// Task 01: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/cart-total.js'
import * as fixed from '../fixed/cart-total.js'

const items = () => [
  { name: 'pen', price: '100', quantity: 1 },
  { name: 'book', price: '500', quantity: 2 },
]

test('zero discount becomes the default one', () => {
  assert.equal(old.cartTotal(items(), 0).total, 990)
  assert.equal(fixed.cartTotal(items(), 0).total, 1100)
})

test('the comparator returns a boolean, so nothing is reordered', () => {
  assert.equal(old.cartTotal(items(), 0).lines[0].name, 'pen')
  assert.equal(fixed.cartTotal(items(), 0).lines[0].name, 'book')
})

test('sort changes the input array', () => {
  const input = items()
  assert.equal(old.cartTotal(input, 0).lines, input)
  const other = items()
  fixed.cartTotal(other, 0)
  assert.equal(other[0].name, 'pen')
})

test('plus concatenates strings', () => {
  assert.equal(old.addShipping('100', '50'), '10050')
  assert.equal(fixed.addShipping('100', '50'), 150)
})

test('a fraction of a cent is not rounded', () => {
  const one = [{ name: 'x', price: '999', quantity: 1 }]
  assert.equal(old.cartTotal(one, 15).total, 849.15)
  assert.equal(fixed.cartTotal(one, 15).total, 849)
})
