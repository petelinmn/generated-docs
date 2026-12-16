// Task 10: each problem is shown on the original code and checked on the fixed one.
import { test, mock } from 'node:test'
import assert from 'node:assert/strict'
import * as old from '../original/job-queue.js'
import * as fixed from '../fixed/job-queue.js'

const settled = (promise, ms = 50) =>
  Promise.race([
    promise.then(() => 'resolved', () => 'rejected'),
    new Promise((done) => setTimeout(() => done('pending'), ms)),
  ])

test('a failed job stops the queue', async () => {
  const ignore = () => {}
  process.on('unhandledRejection', ignore)
  // The test runner reports unhandled rejections itself, so its listeners are set aside.
  const listeners = process.listeners('unhandledRejection')
  process.removeAllListeners('unhandledRejection')
  process.on('unhandledRejection', ignore)

  const push = old.createQueue({ timeout: 20 })
  const failed = push(async () => {
    throw new Error('boom')
  })
  assert.equal(await settled(failed), 'pending')
  assert.equal(await settled(push(async () => 1)), 'pending')

  process.removeAllListeners('unhandledRejection')
  for (const listener of listeners) process.on('unhandledRejection', listener)

  const good = fixed.createQueue({ timeout: 20 })
  const bad = good(async () => {
    throw new Error('boom')
  })
  assert.equal(await settled(bad), 'rejected')
  assert.equal(await good(async () => 1), 1)
})

test('timers are not cleared', async () => {
  for (const [module, cleared] of [[old, 0], [fixed, 1]]) {
    const spy = mock.method(globalThis, 'clearTimeout')
    await module.createQueue({ timeout: 30 })(async () => 'done')
    assert.equal(spy.mock.callCount(), cleared)
    spy.mock.restore()
  }
})

test('order is kept', async () => {
  const seen = []
  const push = fixed.createQueue()
  await Promise.all([30, 1].map((ms) => push(() => new Promise((done) => setTimeout(() => done(seen.push(ms)), ms)))))
  assert.deepEqual(seen, [30, 1])
})
