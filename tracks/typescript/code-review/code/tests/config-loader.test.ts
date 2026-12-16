// Task 06: each problem is shown on the original code and checked on the fixed one.
import { expect, test } from 'vitest'
import * as old from '../original/config-loader'
import * as fixed from '../fixed/config-loader'

const text = (value: string) => () => Promise.resolve(value)

test('the string "false" turns debugging on', async () => {
  expect((await old.loadConfig(text('{}'), { DEBUG: 'false' })).debug).toBe(true)
  expect((await fixed.loadConfig(text('{}'), { DEBUG: 'false' })).debug).toBe(false)
})

test('return without await skips catch', async () => {
  await expect(old.loadConfig(text('{oops'), {})).rejects.toThrow(SyntaxError)
  const denied = () => Promise.reject(Object.assign(new Error('denied'), { code: 'EACCES' }))
  await expect(old.loadConfig(denied, {})).rejects.toThrow('denied')
  await expect(fixed.loadConfig(denied, {})).rejects.toThrow('denied')
})

test('a missing file', async () => {
  const missing = () => Promise.reject(Object.assign(new Error('no file'), { code: 'ENOENT' }))
  await expect(old.loadConfig(missing, {})).rejects.toThrow('no file')
  expect(await fixed.loadConfig(missing, {})).toEqual({ port: 3000, debug: false })
})

test('the port is not checked', async () => {
  expect((await old.loadConfig(text('{"port": "80"}'), {})).port).toBe('80')
  await expect(fixed.loadConfig(text('{"port": "80"}'), {})).rejects.toThrow('invalid port')
  await expect(fixed.loadConfig(text('{"port": 0}'), {})).rejects.toThrow('invalid port')
})
