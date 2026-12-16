// Task 05: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/event-bus'
import * as fixed from '../fixed/event-bus'

const data = { userId: '1' }

test('unsubscribing twice removes another handler', () => {
  for (const [module, expected] of [[old, 0], [fixed, 1]] as const) {
    const bus = new module.Bus()
    let calls = 0
    const stop = bus.on('login', () => {})
    bus.on('login', () => calls++)
    stop()
    stop()
    bus.emit('login', data)
    expect(calls).toBe(expected)
  }
})

test('unsubscribing during emit skips the next one', () => {
  for (const [module, expected] of [[old, []], [fixed, ['second']]] as const) {
    const bus = new module.Bus()
    const seen: string[] = []
    const stop = bus.on('login', () => stop())
    bus.on('login', () => seen.push('second'))
    bus.emit('login', data)
    expect(seen).toEqual(expected)
  }
})

test('one failure stops the delivery', () => {
  const bus = new old.Bus()
  let calls = 0
  bus.on('login', () => {
    throw new Error('boom')
  })
  bus.on('login', () => calls++)
  expect(() => bus.emit('login', data)).toThrow('boom')
  expect(calls).toBe(0)

  const errors: unknown[] = []
  const good = new fixed.Bus((e) => errors.push(e))
  good.on('login', () => {
    throw new Error('boom')
  })
  good.on('login', () => calls++)
  good.emit('login', data)
  expect(calls).toBe(1)
  expect(errors).toHaveLength(1)
})

test('wrong data does not compile in the fixed version', () => {
  new old.Bus().emit('login', 42)
  // @ts-expect-error: the payload of "login" is { userId: string }
  new fixed.Bus().emit('login', 42)
})
