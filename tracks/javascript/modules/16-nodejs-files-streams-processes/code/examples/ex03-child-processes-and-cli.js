/**
 * Example: running programs without a shell and a small CLI on util.parseArgs.
 *
 * Module: javascript/16-nodejs-files-streams-processes (expert)
 * Run: node examples/ex03-child-processes-and-cli.js
 */

import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
import { parseArgs } from 'node:util';

const run = promisify(execFile);
// no shell: ';echo hacked' stays an ordinary argument
const r = await run(process.execPath, ['-p', 'process.argv.slice(1).join("+")', 'a b', ';echo hacked']);
console.log(r.stdout.trim());
const code = await run(process.execPath, ['-e', 'process.exit(5)']).then(() => 0, (e) => e.code);
console.log('exit code of the child:', code);

function cli(argv) {
  const { values, positionals } = parseArgs({
    args: argv,
    options: { upper: { type: 'boolean', short: 'u' }, times: { type: 'string', default: '1' } },
    allowPositionals: true,
  });
  const word = positionals[0];
  if (!word) { process.exitCode = 2; return 'usage: cli [-u] [--times N] WORD'; }
  const s = values.upper ? word.toUpperCase() : word;
  return Array(Number(values.times)).fill(s).join(' ');
}
console.log(cli(['-u', '--times', '2', 'hi']), '|', cli([]), '| exitCode', process.exitCode);
process.exitCode = 0; // only because this is a teaching example
