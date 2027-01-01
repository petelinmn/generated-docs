---
title: "11 · Threads and limits: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Threads and limits: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A pool of Workers

`pool.js`:

```js
/** Several workers with one compiled module; tasks are given out as workers become free. */
export class Pool {
  #free = []; #queue = []; #waiting = new Map(); #next = 0

  constructor(size = navigator.hardwareConcurrency) {
    for (let i = 0; i < size; i++) {
      const worker = new Worker('worker.js', { type: 'module' })
      worker.onmessage = ({ data: { id, answer } }) => {
        this.#waiting.get(id)(answer)
        this.#waiting.delete(id)
        this.#free.push(worker)
        this.#give()
      }
      this.#free.push(worker)
    }
  }

  run(task) {
    return new Promise((ok) => {
      const id = this.#next++
      this.#waiting.set(id, ok)
      this.#queue.push({ id, ...task })
      this.#give()
    })
  }

  #give() {
    while (this.#free.length && this.#queue.length) this.#free.pop().postMessage(this.#queue.shift())
  }
}
```

`pool.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  import { Pool } from './pool.js'

  const LIMIT = 6_000_000, PARTS = 32 // more parts than workers: the last ones are harder
  const time = async (size) => {
    const pool = new Pool(size)
    await Promise.all(Array.from({ length: size }, () => pool.run({ from: 0, limit: 10 }))) // warm up
    const start = performance.now()
    const parts = Array.from({ length: PARTS }, (_, i) => pool.run({ from: LIMIT / PARTS * i, limit: LIMIT / PARTS * (i + 1) }))
    const sum = (await Promise.all(parts)).reduce((a, b) => a + b)
    return [sum, performance.now() - start]
  }
  const [a, one] = await time(1)
  const [b, four] = await time(4)
  console.log(a === b, 'four workers are at least 2.5 times faster:', one > four * 2.5)
</script>
```

```text
true four workers are at least 2.5 times faster: true
```

- There are more parts than workers: the last numbers take longer to check, and an even division by four would make everyone wait for one.
- The warm-up is needed in order not to count the loading of the `.wasm`.
- A big `ArrayBuffer` is passed as the second argument `postMessage(data, [data.buffer])`: it moves without a copy.

Such a pool requires neither headers nor a special build. Begin with it.

## Shared memory

Sometimes copying is impossible: there are too many data. Then several instances get one memory:

`counter.wat`:

```wat
(module
  (import "env" "memory" (memory 1 1 shared))
  (func (export "add") (param $times i32)
    (loop $again
      (drop (i32.atomic.rmw.add (i32.const 0) (i32.const 1)))
      (i32.store (i32.const 64) (i32.add (i32.load (i32.const 64)) (i32.const 1)))
      (br_if $again (local.tee $times (i32.sub (local.get $times) (i32.const 1)))))))
```

`main.mjs`:

```js
import { readFile } from 'node:fs/promises'
import { Worker, isMainThread, workerData } from 'node:worker_threads'

if (isMainThread) {
  const memory = new WebAssembly.Memory({ initial: 1, maximum: 1, shared: true })
  const module = await WebAssembly.compile(await readFile('counter.wasm'))
  const workers = Array.from({ length: 4 }, () => new Worker(new URL(import.meta.url), { workerData: { memory, module } }))
  await Promise.all(workers.map((w) => new Promise((ok) => w.on('exit', ok))))
  const cells = new Uint32Array(memory.buffer)
  console.log('atomic:', cells[0])
  console.log('ordinary, something is lost:', cells[16] < 4_000_000)
} else {
  const { memory, module } = workerData
  const { exports } = await WebAssembly.instantiate(module, { env: { memory } }) // four instances, one memory
  exports.add(1_000_000)
}
```

```bash
wasm-tools parse counter.wat -o counter.wasm
node main.mjs
```

```text
atomic: 4000000
ordinary, something is lost: true
```

Four threads added one a million times each. The atomic cell is right, the ordinary one lost a part: this is a [data race](../../../rust-systems/modules/06-atomics/overview.en.md). Rust does not let you write it without `unsafe`, but the WebAssembly runtime itself does not protect from it.

## Headers of the site

`SharedArrayBuffer` is available only to an isolated page. Without headers:

`iso.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  console.log('crossOriginIsolated:', crossOriginIsolated)
  console.log('SharedArrayBuffer:', typeof SharedArrayBuffer)
</script>
```

```text
crossOriginIsolated: false
SharedArrayBuffer: undefined
```

With the headers `Cross-Origin-Opener-Policy: same-origin` and `Cross-Origin-Embedder-Policy: require-corp`:

```text
crossOriginIsolated: true
SharedArrayBuffer: function
```

The price: foreign pictures, fonts and widgets without permitting headers stop loading. Check payment and maps before turning it on.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `Atomics.wait` on a page | an exception: waiting is forbidden | only in a Worker |
| a forgotten `onerror` of a Worker | the answer never comes | handle it and reject |
| a Worker is not terminated | memory is taken | `terminate()` |
| isolation turned on for the whole site at once | widgets broke | a separate page |

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Atomics](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [SharedArrayBuffer](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/SharedArrayBuffer)
- [Transferable objects](https://developer.mozilla.org/en-US/docs/Web/API/Web_Workers_API/Transferable_objects)
- [Cross-origin isolation](https://web.dev/articles/coop-coep)
