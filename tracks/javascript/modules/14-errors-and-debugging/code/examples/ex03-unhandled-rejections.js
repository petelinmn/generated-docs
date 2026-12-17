/**
 * Example: what Node.js does with an unhandled rejection and how to observe it.
 *
 * Module: javascript/14-errors-and-debugging (expert)
 * Run: node examples/ex03-unhandled-rejections.js
 */

process.on('unhandledRejection', (reason) => {
  console.log('unhandledRejection:', reason.message);
  process.exitCode = 1; // by default Node.js would terminate with an uncaught exception
});
Promise.reject(new Error('nobody handled me'));

const p = Promise.reject(new Error('handled late'));
setTimeout(() => p.catch(() => console.log('too late: the event was already emitted')), 10);
await new Promise((r) => setTimeout(r, 30));
console.log('exit code will be', process.exitCode);
