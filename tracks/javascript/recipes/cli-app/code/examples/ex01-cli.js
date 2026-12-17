#!/usr/bin/env node
/**
 * Example: a small CLI: parseArgs, validation and exit codes (try -u -n 2 hi there; -n zero; --bogus).
 *
 * Recipe: javascript/cli-app (basics)
 * Run: node examples/ex01-cli.js
 */

import { parseArgs } from 'node:util';

const { values, positionals } = parseArgs({
  options: {
    upper: { type: 'boolean', short: 'u', default: false },
    times: { type: 'string', short: 'n', default: '1' },
  },
  allowPositionals: true,
});

const times = Number(values.times);
if (!Number.isInteger(times) || times < 1) {
  console.error(`error: --times must be a positive integer, got "${values.times}"`);
  process.exit(2); // 2 = usage error
}
const text = positionals.join(' ') || 'hello';
for (let i = 0; i < times; i++) console.log(values.upper ? text.toUpperCase() : text);
