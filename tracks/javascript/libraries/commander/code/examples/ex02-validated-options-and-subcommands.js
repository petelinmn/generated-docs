/**
 * Example: option parsers with errors, exitOverride and subcommands with global options.
 *
 * Library: javascript/commander (advanced)
 * Run: npm install   # once
 *      node examples/ex02-validated-options-and-subcommands.js
 */

import { Command, InvalidArgumentError } from 'commander';

const port = (v) => {
  const n = Number(v);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new InvalidArgumentError('expected 1-65535');
  return n;
};
const build = () =>
  new Command('srv')
    .exitOverride() // throw CommanderError instead of process.exit
    .configureOutput({ writeErr: () => {} })
    .option('--port <n>', 'port', port, 3000);
const ok = build();
ok.parse(['--port', '8080'], { from: 'user' });
console.log(ok.opts());
try { build().parse(['--port', '0'], { from: 'user' }); } catch (e) { console.log(e.code); }

export const add = (file, text) => `added "${text}" to ${file}`; // pure logic: testable without parsing
const program = new Command('todo').option('--file <path>', 'storage file', 'todo.json');
program.command('add <text>').action((text, _o, cmd) => console.log(add(cmd.optsWithGlobals().file, text)));
program.command('list').action(() => console.log('(list)'));
program.parse(['add', 'buy milk'], { from: 'user' });
program.parse(['--file', 'work.json', 'add', 'ship it'], { from: 'user' });
