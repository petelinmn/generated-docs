/** Solution to exercise 1. */
import fsp from 'node:fs/promises';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';

const dir = await fsp.mkdtemp(path.join(os.tmpdir(), 'ex16-'));
const f = path.join(dir, 'text.txt'); await fsp.writeFile(f, 'one two\nthree\n\nfour five six\n');
const text = await fsp.readFile(f, 'utf8');
const lines = text.split('\n').filter(Boolean);
console.log(lines.length, text.split(/\s+/).filter(Boolean).length);
await fsp.rm(dir, { recursive: true, force: true });
