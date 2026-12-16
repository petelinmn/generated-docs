// Task 09: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/memoize'
import * as fixed from '../fixed/memoize'

test('two functions share one cache', async () => {
  const a = old.memoize(async (x: number) => `user ${x}`)
  const b = old.memoize(async (x: number) => `order ${x}`)
  await a(7)
  expect(await b(7)).toBe('user 7')

  const c = fixed.memoize(async (x: number) => `user ${x}`)
  const d = fixed.memoize(async (x: number) => `order ${x}`)
  await c(7)
  expect(await d(7)).toBe('order 7')
})

test('different arguments give the same key', async () => {
  const join = async (a: string, b: string) => `${a}|${b}`
  const bad = old.memoize(join)
  await bad('x,y', 'z')
  expect(await bad('x', 'y,z')).toBe('x,y|z')
  const good = fixed.memoize(join)
  await good('x,y', 'z')
  expect(await good('x', 'y,z')).toBe('x|y,z')
})

test('concurrent calls run twice', async () => {
  for (const [module, expected] of [[old, 2], [fixed, 1]] as const) {
    let calls = 0
    const memo = module.memoize as typeof fixed.memoize
    const f = memo(async (x: number) => (calls++, x))
    await Promise.all([f(1000), f(1000)])
    expect(calls).toBe(expected)
  }
})

test('this is lost', async () => {
  const counter = (memo: typeof fixed.memoize) => ({
    base: 10,
    add: memo(async function (this: { base: number }, x: number) {
      return this.base + x
    }),
  })
  await expect(counter(old.memoize as typeof fixed.memoize).add(12345)).rejects.toThrow(TypeError)
  expect(await counter(fixed.memoize).add(12345)).toBe(12355)
})

test('a failure is not cached', async () => {
  let attempt = 0
  const f = fixed.memoize(async (x: number) => {
    if (++attempt === 1) throw new Error('down')
    return x
  })
  await expect(f(1)).rejects.toThrow('down')
  expect(await f(1)).toBe(1)
})
