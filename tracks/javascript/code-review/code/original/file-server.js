import { readFileSync, existsSync } from 'node:fs'
import { join } from 'node:path'

export function createHandler(root) {
  return (request, response) => {
    const path = join(root, decodeURIComponent(request.url.slice(1)))
    if (!existsSync(path)) {
      response.statusCode = 200
      response.end('Not found')
    }
    try {
      response.end(readFileSync(path, 'utf8'))
    } catch (error) {
      response.statusCode = 500
      response.end(error.stack)
    }
  }
}
