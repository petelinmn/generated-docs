/**
 * Example: the same line behaves differently in ESM (strict) and CommonJS (sloppy).
 *
 * Module: javascript/01-environment (advanced)
 * Run: node examples/ex02-esm-vs-cjs.js
 */
import { execFileSync } from 'node:child_process';
import { mkdtempSync, writeFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const code = 'undeclared = 5; console.log(typeof globalThis.undeclared);';
const dir = mkdtempSync(join(tmpdir(), 'learn-js-'));
writeFileSync(join(dir, 'package.json'), '{"type":"module"}');
writeFileSync(join(dir, 'a.js'), code);
writeFileSync(join(dir, 'a.cjs'), code);

for (const file of ['a.js', 'a.cjs']) {
  try {
    const out = execFileSync(process.execPath, [join(dir, file)], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] });
    console.log(file, '->', out.trim());
  } catch (error) {
    console.log(file, '->', String(error.stderr).split('\n').find((l) => l.includes('Error')));
  }
}
rmSync(dir, { recursive: true, force: true });
