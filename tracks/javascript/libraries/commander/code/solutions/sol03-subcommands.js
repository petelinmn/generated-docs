/** Solution to exercise 3. */
import { Command } from 'commander';
export const add = (file, text) => `added "${text}" to ${file}`;
const program = new Command('todo').option('--file <path>', 'storage file', 'todo.json');
program.command('add <text>').action((text, _o, cmd) => console.log(add(cmd.optsWithGlobals().file, text)));
program.command('list').action(() => console.log('(list)'));
program.parse(['add', 'buy milk'], { from: 'user' });
