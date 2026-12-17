/** Solution to exercise 2. */
import http from 'node:http';
async function readJson(req, limit = 100) {
  const chunks = [];
  let size = 0;
  for await (const c of req) {
    size += c.length;
    if (size > limit) throw Object.assign(new Error('too large'), { status: 413 });
    chunks.push(c);
  }
  try {
    return JSON.parse(Buffer.concat(chunks).toString());
  } catch {
    throw Object.assign(new Error('bad json'), { status: 400 });
  }
}
const server = http.createServer(async (req, res) => {
  try {
    const { a, b } = await readJson(req);
    res.writeHead(200, { 'content-type': 'application/json' }).end(JSON.stringify({ sum: a + b }));
  } catch (e) {
    res.writeHead(e.status ?? 500).end(e.message);
  }
});
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const url = `http://127.0.0.1:${server.address().port}/sum`;
const status = async (body) => (await fetch(url, { method: 'POST', body })).status;
console.log(await status('{"a":1,"b":2}'), await status('{x'), await status(JSON.stringify({ a: 'x'.repeat(200) })));
server.closeAllConnections();
await new Promise((r) => server.close(r));
