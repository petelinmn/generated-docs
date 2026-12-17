/** Solution to exercise 2. */
import { spawnSync } from 'node:child_process';

const src = `
  let data = "";
  for await (const chunk of process.stdin) data += chunk;
  console.log(data.split("\\n").filter(Boolean).length);
`;
const r = spawnSync(process.execPath, ['--input-type=module', '-e', src], { input: 'a\nb\nc\n', encoding: 'utf8' });
console.log(r.stdout.trim(), r.status);
