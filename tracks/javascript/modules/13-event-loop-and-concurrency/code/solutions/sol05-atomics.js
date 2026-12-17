/** Solution to exercise 5. */
import { Worker } from 'node:worker_threads';
const sab = new SharedArrayBuffer(4); const ia = new Int32Array(sab);
const code = `import { workerData } from 'node:worker_threads'; const a = new Int32Array(workerData); for (let i = 0; i < 500; i++) Atomics.add(a, 0, 1);`;
await Promise.all([1, 2, 3].map(() => new Promise((r) => new Worker(code, { eval: true, workerData: sab }).on('exit', r))));
console.log(Atomics.load(ia, 0));
