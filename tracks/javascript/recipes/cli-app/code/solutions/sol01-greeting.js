/** Solution to exercise 1. */
import { parseArgs } from 'node:util';

function greet(argv) {
  const { values } = parseArgs({ args: argv, options: { name: { type: 'string' }, shout: { type: 'boolean' } } });
  if (!values.name) return { code: 2, err: 'error: --name is required' };
  const text = `Hello, ${values.name}!`;
  return { code: 0, out: values.shout ? text.toUpperCase() : text };
}

console.log(greet(['--name', 'Ann', '--shout']));
console.log(greet([]));
