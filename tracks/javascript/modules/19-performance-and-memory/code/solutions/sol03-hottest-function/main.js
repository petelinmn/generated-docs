/** Solution to exercise 3: node solutions/sol03-hottest-function/main.js (prints `heavy`) */
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readdirSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

const dir = mkdtempSync(join(tmpdir(), 'prof-'));
execFileSync(process.execPath, ['--cpu-prof', `--cpu-prof-dir=${dir}`, fileURLToPath(new URL('./app.mjs', import.meta.url))]);
const profile = JSON.parse(readFileSync(join(dir, readdirSync(dir)[0]), 'utf8'));
const hits = new Map();
for (const id of profile.samples) hits.set(id, (hits.get(id) ?? 0) + 1);
const byName = new Map();
for (const n of profile.nodes) {
  const name = n.callFrame.functionName || '(anonymous)';
  byName.set(name, (byName.get(name) ?? 0) + (hits.get(n.id) ?? 0));
}
console.log([...byName].sort((a, b) => b[1] - a[1])[0][0]);
rmSync(dir, { recursive: true, force: true });
