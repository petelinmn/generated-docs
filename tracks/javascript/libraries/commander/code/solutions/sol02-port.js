/** Solution to exercise 2. */
import { Command, InvalidArgumentError } from 'commander';
const port = (v) => {
  const n = Number(v);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new InvalidArgumentError('expected 1-65535');
  return n;
};
const build = () => new Command('srv').exitOverride().configureOutput({ writeErr: () => {} }).option('--port <n>', 'port', port, 3000);
const ok = build();
ok.parse(['--port', '8080'], { from: 'user' });
console.log(ok.opts());
try { build().parse(['--port', '0'], { from: 'user' }); } catch (e) { console.log(e.code); }
