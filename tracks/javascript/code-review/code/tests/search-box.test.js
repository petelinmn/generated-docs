// Task 07: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/search-box.js'
import * as fixed from '../fixed/search-box.js'

const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms))
const reply = (items, status = 200) => ({ ok: status < 400, status, json: async () => ({ items }) })

async function outOfOrder(module) {
  const shown = []
  const fetch = async (url) => {
    const slow = url.endsWith('q=a')
    await wait(slow ? 60 : 5)
    return reply([slow ? 'old' : 'new'])
  }
  const input = module.createSearch(fetch, (items) => shown.push(items[0]), 1)
  input('a')
  await wait(15)
  input('ab')
  await wait(90)
  return shown
}

test('a slow old answer overwrites the new one', async () => {
  assert.deepEqual(await outOfOrder(old), ['new', 'old'])
  assert.deepEqual(await outOfOrder(fixed), ['new'])
})

async function url(module) {
  let seen
  const input = module.createSearch(async (value) => ((seen = value), reply([])), () => {}, 1)
  input('a&b=1')
  await wait(20)
  return seen
}

test('the query is not encoded', async () => {
  assert.equal(await url(old), '/search?q=a&b=1')
  assert.equal(await url(fixed), '/search?q=a%26b%3D1')
})

test('a server error looks like no results', async () => {
  const fetch = async () => reply(undefined, 500)
  const shown = []
  old.createSearch(fetch, (items) => shown.push(items), 1)('x')
  await wait(20)
  assert.deepEqual(shown, [[]])

  const errors = []
  fixed.createSearch(fetch, () => assert.fail('must not be called'), 1, (e) => errors.push(e.message))('x')
  await wait(20)
  assert.deepEqual(errors, ['HTTP 500'])
})
