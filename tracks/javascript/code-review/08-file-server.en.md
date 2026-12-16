---
title: "08 · Serving files over HTTP"
lang: en
track: javascript
kind: code-review
doc: task
slug: 08-file-server
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 08 · Serving files over HTTP 🟡

🌐 [Русский](08-file-server.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A small server returns files from the `root` folder. Requirements:

- Only files inside `root` are served.
- A missing file gives status 404, other errors give 500 without details.
- Files may be large and binary.
- The server must not stop while reading.

## Code

`file-server.js`:

```javascript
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 3 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 6 · blocker · path traversal**

`join` collapses `..`, and `..%2fsecret.txt` after decoding leaves `root`. Any file the process can read is exposed. `resolve` the path and check it starts with `root + sep`. Also `request.url` carries the query string: parse it with `URL`.

**PR comment:** "Blocker: any file on disk can be read"

</details>

<details><summary>Problem 2</summary>

**Line 9 · blocker · a request for a missing file crashes the server**

There is no `return`: after `end` execution goes on, `readFileSync` throws `ENOENT`, and `catch` calls `end` a second time. That is an `error` event with code `ERR_STREAM_WRITE_AFTER_END` and no handler, so the Node.js process exits. Any visitor stops the server with one request. The status is also 200 instead of 404.

**PR comment:** "Blocker: a missing file crashes the server. Use 404 and `return`"

</details>

<details><summary>Problem 3</summary>

**Line 12 · blocker · a blocking read of the whole file that damages binary data**

`readFileSync` stops the event loop: while a large file is read the server answers nobody, and the whole file sits in memory. `'utf8'` corrupts images. Stream it: `pipeline(createReadStream(path), response)`.

**PR comment:** "Blocker: stream it instead of `readFileSync`"

</details>

<details><summary>Problem 4</summary>

**Line 15 · important · the stack trace goes to the client**

A stack reveals server paths and code structure. Give the client a generic message and log the details.

**PR comment:** "Do not expose `error.stack`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 6.** Decoding the URL is required: without it a file with a space in its name is not found. The problem is not the decoding but the missing path check after it.

</details>

<details><summary>Comments that do not count</summary>

No `Content-Type` is set. `existsSync` before reading is a race: the file may vanish. A malformed `%` sequence throws `URIError` before the `try`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/file-server.js](code/fixed/file-server.js), [code/tests/file-server.test.js](code/tests/file-server.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/file-server.test.js
```

</details>

<details><summary>Related materials</summary>

- [Node.js: files, streams, processes](../modules/16-nodejs-files-streams-processes/overview.en.md)
- [Security](../modules/20-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [path.resolve](https://nodejs.org/api/path.html#pathresolvepaths)
- [stream.pipeline](https://nodejs.org/api/stream.html#streampipelinesource-transforms-destination-options)

</details>
