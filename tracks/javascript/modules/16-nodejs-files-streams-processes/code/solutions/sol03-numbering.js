/** Solution to exercise 3. */
import fsp from 'node:fs/promises';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import readline from 'node:readline';
import { Readable, Transform } from 'node:stream';
import { pipeline } from 'node:stream/promises';

const dir = await fsp.mkdtemp(path.join(os.tmpdir(), 'ex16-'));
const f = path.join(dir, 'text.txt'); await fsp.writeFile(f, 'one two\nthree\n\nfour five six\n');
let n = 0; const out = path.join(dir, 'numbered.txt');
const rl = readline.createInterface({ input: fs.createReadStream(f) });
const numberer = new Transform({ objectMode: true, transform(line, enc, cb) { cb(null, `${++n}: ${line}\n`); } });
await pipeline(Readable.from(rl), numberer, fs.createWriteStream(out));
console.log(JSON.stringify(await fsp.readFile(out, 'utf8')));
await fsp.rm(dir, { recursive: true, force: true });
