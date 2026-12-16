// Task 03: each problem is shown on the original code and checked on the fixed one.
import { test } from 'node:test'
import assert from 'node:assert/strict'
import { EventEmitter } from 'node:events'
import * as old from '../original/event-counter.js'
import * as fixed from '../fixed/event-counter.js'

test('the handler loses this', () => {
  const emitter = new EventEmitter()
  new old.Tracker().listen(emitter)
  assert.throws(() => emitter.emit('click', { id: 'a' }), TypeError)
})

test('a bound copy cannot be unsubscribed', () => {
  const emitter = new EventEmitter()
  const stop = new old.Tracker().listen(emitter)
  stop()
  assert.equal(emitter.listenerCount('click'), 1)

  const other = new EventEmitter()
  new fixed.Tracker().listen(other)()
  assert.equal(other.listenerCount('click'), 0)
})

test('a plain object has inherited keys', () => {
  const tracker = new old.Tracker()
  tracker.handle({ id: 'constructor' })
  assert.match(String(tracker.counts.constructor), /function/)

  const good = new fixed.Tracker()
  good.handle({ id: 'constructor' })
  assert.equal(good.counts.get('constructor'), 1)
})

test('top returns the rarest first', () => {
  const fill = (tracker) => ['a', 'b', 'b'].forEach((id) => tracker.handle({ id }))
  const bad = new old.Tracker()
  fill(bad)
  assert.deepEqual(bad.top(1), ['a'])
  const good = new fixed.Tracker()
  fill(good)
  assert.deepEqual(good.top(1), ['b'])
})
