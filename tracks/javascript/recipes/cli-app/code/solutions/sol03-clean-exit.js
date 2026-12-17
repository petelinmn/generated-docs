/** Solution to exercise 3. */
// On Linux/macOS prints: "" 130. On Windows the signal cannot be caught, so it prints: "" null.
import { spawn } from 'node:child_process';

const src = `
  process.on("SIGINT", () => { console.log("bye"); process.exit(130); });
  setInterval(() => process.stdout.write("."), 100);
`;
const child = spawn(process.execPath, ['-e', src]);
let out = '';
child.stdout.on('data', (d) => {
  if (!out) child.kill('SIGINT');
  out += d;
});
child.on('close', (code) => console.log(JSON.stringify(out.replace(/\.+/, '')), code));
