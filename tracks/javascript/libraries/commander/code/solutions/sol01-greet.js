/** Solution to exercise 1. */
import { Command } from 'commander';
function run(argv) {
  new Command('greet')
    .argument('<name>')
    .option('--shout')
    .action((name, o) => {
      const text = `Hello, ${name}!`;
      console.log(o.shout ? text.toUpperCase() : text);
    })
    .parse(argv, { from: 'user' });
}
run(['Ann', '--shout']);
run(['Ann']);
