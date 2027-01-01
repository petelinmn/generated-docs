---
title: "11 · Потоки и ограничения: продвинутая теория"
lang: ru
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

# 11 · Потоки и ограничения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Пул Worker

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

- Частей больше, чем рабочих: последние числа проверяются дольше, и ровное деление на четыре заставило бы ждать одного.
- Прогрев нужен, чтобы не считать загрузку `.wasm`.
- Большой `ArrayBuffer` передают вторым аргументом `postMessage(data, [data.buffer])`: он переезжает без копии.

Такой пул не требует ни заголовков, ни особой сборки. Начинайте с него.

## Общая память

Иногда копировать нельзя: данных слишком много. Тогда несколько экземпляров получают одну память:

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

Четыре потока по миллиону раз прибавили единицу. Атомарная ячейка верна, обычная потеряла часть: это [гонка данных](../../../rust-systems/modules/06-atomics/overview.ru.md). Rust не даст написать её без `unsafe`, но среда WebAssembly сама от неё не защищает.

## Заголовки сайта

`SharedArrayBuffer` доступен только изолированной странице. Без заголовков:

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

С заголовками `Cross-Origin-Opener-Policy: same-origin` и `Cross-Origin-Embedder-Policy: require-corp`:

```text
crossOriginIsolated: true
SharedArrayBuffer: function
```

Цена: чужие картинки, шрифты и виджеты без разрешающих заголовков перестанут загружаться. Проверьте оплату и карты до включения.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `Atomics.wait` на странице | исключение: ждать нельзя | только в Worker |
| забытый `onerror` у Worker | ответ не придёт никогда | обработать и отклонить |
| Worker не завершён | память занята | `terminate()` |
| изоляция включена сразу для всего сайта | сломались виджеты | отдельная страница |

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Атомики](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [SharedArrayBuffer](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/SharedArrayBuffer)
- [Transferable objects](https://developer.mozilla.org/en-US/docs/Web/API/Web_Workers_API/Transferable_objects)
- [Cross-origin isolation](https://web.dev/articles/coop-coep)
