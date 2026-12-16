// Task 08: each problem is shown on the original code and checked on the fixed one.
import { test, before, after } from 'node:test'
import assert from 'node:assert/strict'
import { createServer, get } from 'node:http'
import { mkdtemp, mkdir, writeFile, rm } from 'node:fs/promises'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import * as old from '../original/file-server.js'
import * as fixed from '../fixed/file-server.js'

let dir
const root = () => join(dir, 'public')

before(async () => {
  dir = await mkdtemp(join(tmpdir(), 'review-'))
  await mkdir(root())
  await writeFile(join(dir, 'secret.txt'), 'top secret')
  await writeFile(join(root(), 'image.bin'), Buffer.from([0xff, 0xfe, 0x00]))
})
after(() => rm(dir, { recursive: true, force: true }))

async function request(module, path, errors = []) {
  const handler = module.createHandler(root())
  const server = createServer((req, res) => {
    // Without a listener this error would take the whole process down.
    res.on('error', (error) => errors.push(error.code))
    handler(req, res)
  })
  await new Promise((done) => server.listen(0, '127.0.0.1', done))
  const result = await new Promise((done) => {
    // http.get keeps "%2e%2e" as it is; fetch would normalise it away.
    get({ port: server.address().port, host: '127.0.0.1', path }, (response) => {
      const chunks = []
      response.on('data', (c) => chunks.push(c))
      response.on('end', () => done({ status: response.statusCode, body: Buffer.concat(chunks) }))
    })
  })
  server.close()
  return result
}

test('path traversal', async () => {
  assert.equal((await request(old, '/..%2fsecret.txt')).body.toString(), 'top secret')
  assert.equal((await request(fixed, '/..%2fsecret.txt')).status, 404)
})

test('a missing file writes to a finished response', async () => {
  const errors = []
  assert.equal((await request(old, '/nothing', errors)).status, 200)
  assert.deepEqual(errors, ['ERR_STREAM_WRITE_AFTER_END'])
  assert.equal((await request(fixed, '/nothing')).status, 404)
})

test('binary files are damaged by utf8', async () => {
  assert.notDeepEqual((await request(old, '/image.bin')).body, Buffer.from([0xff, 0xfe, 0x00]))
  assert.deepEqual((await request(fixed, '/image.bin')).body, Buffer.from([0xff, 0xfe, 0x00]))
})

test('the stack trace is sent to the client', async () => {
  assert.match((await request(old, '/')).body.toString(), /at /)
  assert.doesNotMatch((await request(fixed, '/')).body.toString(), /at /)
})
