/**
 * Example: a pure command function (testable without a process) plus a thin stdin wrapper; try: printf "a\nb\n" | node examples/ex02-stdin-and-testable-core.js.
 *
 * Recipe: javascript/cli-app (advanced)
 * Run: node examples/ex02-stdin-and-testable-core.js
 */

import { parseArgs } from 'node:util';

// Pure core: arguments in, { code, out, err } out. No process.exit, no console.
export function run(argv, stdinText = '') {
  let parsed;
  try {
    parsed = parseArgs({ args: argv, options: { count: { type: 'boolean', short: 'c' } }, allowPositionals: true });
  } catch (e) {
    return { code: 2, err: `error: ${e.message.split('.')[0]}` };
  }
  const lines = stdinText.split('\n').filter(Boolean);
  return { code: 0, out: parsed.values.count ? String(lines.length) : lines.join('\n') };
}

// Thin shell: the only place that touches the process.
if (import.meta.main) {
  let data = '';
  if (!process.stdin.isTTY) for await (const chunk of process.stdin) data += chunk;
  const r = run(process.argv.slice(2), data);
  if (r.out !== undefined) console.log(r.out);
  if (r.err) console.error(r.err);
  process.exitCode = r.code;
}
