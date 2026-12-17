/** Solution to exercise 4. */
import { Worker } from 'node:worker_threads';
const runWorker = (n) => new Promise((res, rej) => {
  const w = new Worker(`import { parentPort, workerData } from 'node:worker_threads'; let s = 0; for (let i = 0; i < workerData; i++) s += i; parentPort.postMessage(s);`, { eval: true, workerData: n });
  w.once('message', res); w.once('error', rej);
});
console.log(await runWorker(1e6), (await Promise.all([runWorker(10), runWorker(100)])).join(','));
