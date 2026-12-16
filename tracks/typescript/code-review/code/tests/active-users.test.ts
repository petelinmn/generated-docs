// Task 08: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/active-users'
import * as fixed from '../fixed/active-users'

const user = (id: number) => ({ id, name: `u${id}` })
const pages = (map: Record<string, { items: { id: number; name: string }[]; next: string | null }>) =>
  (cursor: string) => Promise.resolve(map[cursor]!)

test('an async filter keeps everyone', async () => {
  const get = pages({ '': { items: [user(1), user(2)], next: null } })
  const onlyFirst = async (id: number) => id === 1
  expect(await old.activeUsers(get, onlyFirst)).toHaveLength(2)
  expect(await fixed.activeUsers(get, onlyFirst)).toEqual([user(1)])
})

test('a Set compares objects by reference', async () => {
  const get = pages({ '': { items: [user(1)], next: 'b' }, b: { items: [user(1)], next: null } })
  const yes = async () => true
  expect(await old.activeUsers(get, yes)).toHaveLength(2)
  expect(await fixed.activeUsers(get, yes)).toHaveLength(1)
})

test('a repeated cursor loops for ever', async () => {
  let calls = 0
  const get = async () => {
    if (++calls > 5) throw new Error('stopped by the test')
    return { items: [], next: 'same' }
  }
  await expect(old.activeUsers(get, async () => true)).rejects.toThrow('stopped by the test')
  calls = 0
  await expect(fixed.activeUsers(get, async () => true)).rejects.toThrow('repeated cursor')
})
