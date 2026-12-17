/**
 * Example: reading and writing files, a gzip round trip with pipeline, always inside a temporary folder.
 *
 * Module: javascript/16-nodejs-files-streams-processes (basics)
 * Run: node examples/ex01-files-and-gzip.js
 */

import fsp from 'node:fs/promises';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import zlib from 'node:zlib';
import { pipeline } from 'node:stream/promises';

const dir = await fsp.mkdtemp(path.join(os.tmpdir(), 'ex16-'));
try {
  const f = path.join(dir, 'text.txt');
  await fsp.writeFile(f, 'one two\nthree\n\nfour five six\n');
  const text = await fsp.readFile(f, 'utf8');
  console.log('non-empty lines:', text.split('\n').filter(Boolean).length, 'words:', text.split(/\s+/).filter(Boolean).length);

  const gz = f + '.gz';
  const back = path.join(dir, 'back.txt');
  await pipeline(fs.createReadStream(f), zlib.createGzip(), fs.createWriteStream(gz));
  await pipeline(fs.createReadStream(gz), zlib.createGunzip(), fs.createWriteStream(back));
  console.log('round trip equals the original:', (await fsp.readFile(back, 'utf8')) === text);
  console.log('directory:', (await fsp.readdir(dir)).sort());
} finally {
  await fsp.rm(dir, { recursive: true, force: true }); // clean up after yourself
}
