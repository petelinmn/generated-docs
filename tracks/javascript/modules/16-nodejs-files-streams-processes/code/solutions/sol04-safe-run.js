/** Solution to exercise 4. */
import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
const run = promisify(execFile);
const r = await run(process.execPath, ['-p', 'process.argv.slice(1).join("+")', 'a b', ';echo hacked']);
console.log(r.stdout.trim());
const failed = await run(process.execPath, ['-e', 'process.exit(5)']).then(() => 0, (e) => e.code);
console.log(failed);
