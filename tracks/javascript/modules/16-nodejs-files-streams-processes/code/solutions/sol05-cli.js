/** Solution to exercise 5. */
import { parseArgs } from 'node:util';
function cli(argv) {
  const { values, positionals } = parseArgs({ args: argv, options: { upper: { type: 'boolean', short: 'u' }, times: { type: 'string', default: '1' } }, allowPositionals: true });
  const word = positionals[0]; if (!word) { process.exitCode = 2; return 'usage: cli [-u] [--times N] WORD'; }
  const s = values.upper ? word.toUpperCase() : word; return Array(Number(values.times)).fill(s).join(' ');
}
console.log(cli(['-u', '--times', '2', 'hi']), '|', cli([]), '| exitCode', process.exitCode);
process.exitCode = 0;
