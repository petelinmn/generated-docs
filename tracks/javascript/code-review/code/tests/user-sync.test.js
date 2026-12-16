// Task 06: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/user-sync.js'
import * as fixed from '../fixed/user-sync.js'

const users = Array.from({ length: 6 }, (_, i) => ({ id: i }))
const pause = () => new Promise((resolve) => setTimeout(resolve, 5))

test('the function returns before the saves finish', async () => {
  assert.equal((await old.syncUsers(users, pause)).saved, 0)
  assert.equal((await fixed.syncUsers(users, pause)).saved, 6)
})

test('a rejected promise escapes try/catch', async () => {
  const caught = []
  const save = () => {
    const promise = Promise.reject(new Error('down'))
    const then = promise.then.bind(promise)
    // Observe the rejection here, so that the test runner does not fail on it.
    promise.then = (ok) => {
      const next = then(ok)
      next.catch((error) => caught.push(error))
      return next
    }
    return promise
  }
  const result = await old.syncUsers([{ id: 1 }], save)
  await pause()
  assert.deepEqual(result.failed, [])
  assert.equal(caught.length, 1)

  const good = await fixed.syncUsers([{ id: 1 }], () => Promise.reject(new Error('down')))
  assert.deepEqual(good.failed, [1])
})

async function peak(module) {
  let running = 0
  let max = 0
  await module.syncUsers(users, async () => {
    max = Math.max(max, ++running)
    await pause()
    running--
  }, 2)
  return max
}

test('the limit is ignored', async () => {
  assert.equal(await peak(old), 6)
  assert.equal(await peak(fixed), 2)
})
