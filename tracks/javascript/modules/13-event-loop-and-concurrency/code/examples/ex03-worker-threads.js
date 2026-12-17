/**
 * Example: CPU work in worker threads and a shared counter with Atomics.
 *
 * Module: javascript/13-event-loop-and-concurrency (expert)
 * Run: node examples/ex03-worker-threads.js
 */

import { Worker } from 'node:worker_threads';

const runWorker = (n) => new Promise((res, rej) => {
  const code = `import { parentPort, workerData } from 'node:worker_threads';
    let s = 0; for (let i = 0; i < workerData; i++) s += i; parentPort.postMessage(s);`;
  const w = new Worker(code, { eval: true, workerData: n });
  w.once('message', res);
  w.once('error', rej);
});
console.log(await runWorker(1e6), (await Promise.all([runWorker(10), runWorker(100)])).join(','));

const sab = new SharedArrayBuffer(4);
const view = new Int32Array(sab);
const code = `import { workerData } from 'node:worker_threads';
  const a = new Int32Array(workerData); for (let i = 0; i < 500; i++) Atomics.add(a, 0, 1);`;
await Promise.all([1, 2, 3].map(() => new Promise((r) => new Worker(code, { eval: true, workerData: sab }).on('exit', r))));
console.log('no lost updates with Atomics.add:', Atomics.load(view, 0));
