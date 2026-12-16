// Task 10: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/money-transfer'
import * as fixed from '../fixed/money-transfer'

function memory(initial: Record<string, number>, failOn?: string) {
  const data = new Map(Object.entries(initial))
  return {
    data,
    get: async (id: string) => data.get(id),
    set: async (id: string, balance: number) => {
      if (id === failOn) throw new Error('write failed')
      data.set(id, balance)
    },
  }
}

const total = (data: Map<string, number>) => [...data.values()].reduce((a, b) => a + b, 0)

test('concurrent transfers create money', async () => {
  const bad = memory({ a: 100, b: 0, c: 0 })
  await Promise.all([old.transfer(bad, 'a', 'b', 100), old.transfer(bad, 'a', 'c', 100)])
  expect(total(bad.data)).toBe(200)

  const good = memory({ a: 100, b: 0, c: 0 })
  const results = await Promise.all([fixed.transfer(good, 'a', 'b', 100), fixed.transfer(good, 'a', 'c', 100)])
  expect(results).toEqual([true, false])
  expect(total(good.data)).toBe(100)
})

test('a transfer to oneself', async () => {
  const bad = memory({ a: 100 })
  await old.transfer(bad, 'a', 'a', 40)
  expect(bad.data.get('a')).toBe(140)
  const good = memory({ a: 100 })
  await fixed.transfer(good, 'a', 'a', 40)
  expect(good.data.get('a')).toBe(100)
})

test('a negative amount', async () => {
  const bad = memory({ a: 0, b: 100 })
  await old.transfer(bad, 'a', 'b', -50)
  expect(bad.data.get('a')).toBe(50)
  await expect(fixed.transfer(memory({ a: 0, b: 100 }), 'a', 'b', -50)).rejects.toThrow(RangeError)
})

test('an unknown sender', async () => {
  const bad = memory({ b: 0 })
  expect(await old.transfer(bad, 'ghost', 'b', 10)).toBe(true)
  expect(bad.data.get('ghost')).toBeNaN()
  await expect(fixed.transfer(memory({ b: 0 }), 'ghost', 'b', 10)).rejects.toThrow('unknown account')
})

test('a failed credit', async () => {
  const bad = memory({ a: 100, b: 0 }, 'b')
  await expect(old.transfer(bad, 'a', 'b', 30)).rejects.toThrow()
  expect(bad.data.get('a')).toBe(70)
  const good = memory({ a: 100, b: 0 }, 'b')
  await expect(fixed.transfer(good, 'a', 'b', 30)).rejects.toThrow('write failed')
  expect(good.data.get('a')).toBe(100)
})
