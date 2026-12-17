/**
 * Example: a Transform stream numbering lines read with readline.
 *
 * Module: javascript/16-nodejs-files-streams-processes (advanced)
 * Run: node examples/ex02-line-numbering-stream.js
 */

import fsp from 'node:fs/promises';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import readline from 'node:readline';
import { Readable, Transform } from 'node:stream';
import { pipeline } from 'node:stream/promises';

const dir = await fsp.mkdtemp(path.join(os.tmpdir(), 'ex16-'));
try {
  const input = path.join(dir, 'in.txt');
  const out = path.join(dir, 'numbered.txt');
  await fsp.writeFile(input, 'one two\nthree\n\nfour five six\n');

  let n = 0;
  const rl = readline.createInterface({ input: fs.createReadStream(input) });
  const numberer = new Transform({ objectMode: true, transform(line, enc, cb) { cb(null, `${++n}: ${line}\n`); } });
  await pipeline(Readable.from(rl), numberer, fs.createWriteStream(out)); // backpressure and errors are handled for us
  console.log(JSON.stringify(await fsp.readFile(out, 'utf8')));
} finally {
  await fsp.rm(dir, { recursive: true, force: true });
}
