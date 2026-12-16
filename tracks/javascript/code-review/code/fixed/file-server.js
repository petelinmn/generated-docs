import { createReadStream } from 'node:fs'
import { stat } from 'node:fs/promises'
import { resolve, sep } from 'node:path'
import { pipeline } from 'node:stream/promises'

export function createHandler(root) {
  const base = resolve(root)

  return async (request, response) => {
    const fail = (status, message) => {
      response.statusCode = status
      response.end(message)
    }
    try {
      const { pathname } = new URL(request.url, 'http://localhost')
      const path = resolve(base, '.' + decodeURIComponent(pathname))
      if (!path.startsWith(base + sep)) return fail(404, 'Not found')

      const info = await stat(path)
      if (!info.isFile()) return fail(404, 'Not found')

      await pipeline(createReadStream(path), response)
    } catch (error) {
      if (response.headersSent) return response.destroy()
      fail(error.code === 'ENOENT' ? 404 : 500, error.code === 'ENOENT' ? 'Not found' : 'Server error')
    }
  }
}
