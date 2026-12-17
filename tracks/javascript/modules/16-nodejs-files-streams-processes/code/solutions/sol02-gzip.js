/** Solution to exercise 2. */
import fsp from 'node:fs/promises';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import zlib from 'node:zlib';
import { pipeline } from 'node:stream/promises';

const dir = await fsp.mkdtemp(path.join(os.tmpdir(), 'ex16-'));
const f = path.join(dir, 'text.txt'); await fsp.writeFile(f, 'one two\nthree\n\nfour five six\n');
const text = await fsp.readFile(f, 'utf8');
const gz = f + '.gz'; const back = path.join(dir, 'back.txt');
await pipeline(fs.createReadStream(f), zlib.createGzip(), fs.createWriteStream(gz));
await pipeline(fs.createReadStream(gz), zlib.createGunzip(), fs.createWriteStream(back));
console.log((await fsp.readFile(back, 'utf8')) === text);
await fsp.rm(dir, { recursive: true, force: true });
