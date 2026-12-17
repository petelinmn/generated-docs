/**
 * Example: find the hottest function with the built-in CPU profiler (--cpu-prof).
 *
 * Module: javascript/19-performance-and-memory (expert)
 * Run: node examples/ex03-cpu-profile/main.js
 */
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readdirSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const dir = mkdtempSync(join(tmpdir(), 'prof-'));
try {
  execFileSync(process.execPath, ['--cpu-prof', `--cpu-prof-dir=${dir}`, new URL('./app.mjs', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1')]);
  const profile = JSON.parse(readFileSync(join(dir, readdirSync(dir)[0]), 'utf8'));
  const hits = new Map();
  for (const id of profile.samples) hits.set(id, (hits.get(id) ?? 0) + 1);
  const byName = new Map();
  for (const n of profile.nodes) {
    const name = n.callFrame.functionName || '(anonymous)';
    byName.set(name, (byName.get(name) ?? 0) + (hits.get(n.id) ?? 0));
  }
  console.log([...byName].sort((a, b) => b[1] - a[1]).slice(0, 3));
} finally {
  rmSync(dir, { recursive: true, force: true });
}
