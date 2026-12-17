/**
 * Example: a command with an argument and a flag, run from an array of arguments.
 *
 * Library: javascript/commander (basics)
 * Run: npm install   # once
 *      node examples/ex01-greet-command.js
 */

import { Command } from 'commander';

function run(argv) {
  new Command('greet')
    .argument('<name>')
    .option('--shout')
    .action((name, o) => {
      const text = `Hello, ${name}!`;
      console.log(o.shout ? text.toUpperCase() : text);
    })
    .parse(argv, { from: 'user' }); // 'user': argv has no node and script entries
}
run(['Ann', '--shout']);
run(['Ann']);
