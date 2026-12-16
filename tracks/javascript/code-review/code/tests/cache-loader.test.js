// Task 09: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/cache-loader.js'
import * as fixed from '../fixed/cache-loader.js'

function counting(value) {
  const calls = []
  const load = async (key) => {
    calls.push(key)
    return value
  }
  return { load, calls }
}

async function loads(module, value, ...keys) {
  const { load, calls } = counting(value)
  const get = module.createCache(load)
  for (const key of keys) await get(key)
  return calls.length
}

test('falsy values are loaded again', async () => {
  assert.equal(await loads(old, 0, 'a', 'a'), 2)
  assert.equal(await loads(fixed, 0, 'a', 'a'), 1)
})

test('concurrent calls load twice', async () => {
  for (const [module, expected] of [[old, 2], [fixed, 1]]) {
    const { load, calls } = counting(1)
    const get = module.createCache(load)
    await Promise.all([get('a'), get('a')])
    assert.equal(calls.length, expected)
  }
})

test('the size limit', async () => {
  for (const [module, expected] of [[old, 3], [fixed, 4]]) {
    const { load, calls } = counting(1)
    const get = module.createCache(load, { max: 2 })
    for (const key of ['a', 'b', 'c', 'a']) await get(key)
    assert.equal(calls.length, expected)
  }
})

test('a failure is not cached', async () => {
  let attempt = 0
  const get = fixed.createCache(async () => {
    if (++attempt === 1) throw new Error('down')
    return 'ok'
  })
  await assert.rejects(get('a'))
  assert.equal(await get('a'), 'ok')
})

test('inherited keys of a plain object', async () => {
  const { load, calls } = counting('v')
  assert.equal(await old.createCache(load, { ttl: Infinity })('toString'), 'v')
  assert.equal(await fixed.createCache(load)('toString'), 'v')
  assert.equal(calls.length, 2)
})
