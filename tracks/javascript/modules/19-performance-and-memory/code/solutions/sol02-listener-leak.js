/** Solution to exercise 2. */
import { EventEmitter } from 'node:events';
const bus = new EventEmitter();
const controllers = [];
for (let i = 0; i < 3; i++) {
  const ctl = new AbortController();
  const handler = () => {};
  bus.on('data', handler);
  ctl.signal.addEventListener('abort', () => bus.off('data', handler), { once: true });
  controllers.push(ctl);
}
console.log('before:', bus.listenerCount('data'));
controllers.forEach((c) => c.abort());
console.log('after:', bus.listenerCount('data'));
